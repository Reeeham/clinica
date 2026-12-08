using Clinica.Domain.Entities;
using Clinica.Domain.Enums;
using Clinica.Infrastructure.Data;
using Clinica.Infrastructure.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Clinica.Infrastructure.Services;

/// <summary>
/// Background service that runs every 30 minutes and sends WhatsApp reminders
/// for bookings happening the next day.
/// </summary>
public class ReminderDispatcher : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReminderDispatcher> _logger;
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(30);

    public ReminderDispatcher(IServiceScopeFactory scopeFactory, ILogger<ReminderDispatcher> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ReminderDispatcher started. Runs every {Minutes} minutes.", Interval.TotalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DispatchRemindersAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ReminderDispatcher cycle");
            }

            try
            {
                await Task.Delay(Interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    /// <summary>
    /// Public so it can be called manually from the API controller ("Send now" button).
    /// </summary>
    public async Task<(int Sent, int Skipped, int Failed)> DispatchRemindersAsync(CancellationToken ct = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ClinicaDbContext>();
        var sender = scope.ServiceProvider.GetRequiredService<IWhatsAppSender>();

        var now = DateTime.UtcNow;
        var tomorrowStart = now.Date.AddDays(1);
        var tomorrowEnd = tomorrowStart.AddDays(1);

        // Find clinics with reminders enabled
        var clinics = await db.Clinics
            .AsNoTracking()
            .Where(c => c.RemindersEnabled)
            .ToListAsync(ct);

        var sent = 0;
        var skipped = 0;
        var failed = 0;

        foreach (var clinic in clinics)
        {
            // Find bookings tomorrow that are confirmed or pending and haven't had a reminder sent
            var bookings = await db.Bookings
                .AsNoTracking()
                .Include(b => b.Customer)
                .Include(b => b.Service)
                .Include(b => b.Employee)
                .Where(b => b.ClinicId == clinic.Id
                    && b.StartsAt >= tomorrowStart
                    && b.StartsAt < tomorrowEnd
                    && (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Pending)
                    && b.ReminderSentAt == null)
                .ToListAsync(ct);

            foreach (var booking in bookings)
            {
                if (string.IsNullOrEmpty(booking.Customer.Phone))
                {
                    _logger.LogWarning("Skipping booking {Ref} — customer has no phone", booking.Ref);
                    skipped++;
                    continue;
                }

                var template = clinic.ReminderTemplateEn; // Could be locale-aware
                var message = FillTemplate(template, clinic, booking);

                var result = await sender.SendAsync(booking.Customer.Phone, message, ct);

                var reminder = new Reminder
                {
                    Id = Guid.NewGuid(),
                    ClinicId = clinic.Id,
                    BookingId = booking.Id,
                    CustomerId = booking.CustomerId,
                    Phone = booking.Customer.Phone,
                    SentMessage = message,
                    SentAt = result.Success ? DateTime.UtcNow : null,
                    Status = result.Success ? ReminderStatus.Sent : ReminderStatus.Failed,
                    CreatedAt = DateTime.UtcNow,
                };
                db.Reminders.Add(reminder);

                // Update booking reminder fields
                var bookingToUpdate = await db.Bookings.FirstOrDefaultAsync(b => b.Id == booking.Id, ct);
                if (bookingToUpdate != null)
                {
                    bookingToUpdate.ReminderSentAt = result.Success ? DateTime.UtcNow : null;
                    bookingToUpdate.ReminderStatus = result.Success ? ReminderStatus.Sent : ReminderStatus.Failed;
                }

                if (result.Success) sent++;
                else failed++;

                _logger.LogInformation("Reminder for booking {Ref}: {Status}", booking.Ref,
                    result.Success ? "sent" : $"failed — {result.Error}");
            }

            await db.SaveChangesAsync(ct);
        }

        _logger.LogInformation("Reminder dispatch complete: {Sent} sent, {Skipped} skipped, {Failed} failed", sent, skipped, failed);
        return (sent, skipped, failed);
    }

    private static string FillTemplate(string template, Clinic clinic, Booking booking)
    {
        return template
            .Replace("{client_name}", booking.Customer.NameEn)
            .Replace("{date}", booking.StartsAt.ToString("yyyy-MM-dd"))
            .Replace("{time}", booking.StartsAt.ToString("HH:mm"))
            .Replace("{service}", booking.Service?.NameEn ?? "—")
            .Replace("{employee}", booking.Employee?.NameEn ?? "—")
            .Replace("{clinic_name}", clinic.NameEn);
    }
}
