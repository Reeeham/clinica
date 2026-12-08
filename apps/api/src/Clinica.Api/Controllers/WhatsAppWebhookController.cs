using Clinica.Domain.Entities;
using Clinica.Domain.Enums;
using Clinica.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinica.Api.Controllers;

/// <summary>
/// Receives inbound WhatsApp messages from Twilio webhook.
/// Clients reply "1" to confirm or "2" to cancel their appointment.
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("api/webhooks/whatsapp")]
public class WhatsAppWebhookController : ControllerBase
{
    private readonly ClinicaDbContext _db;

    public WhatsAppWebhookController(ClinicaDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> Receive([FromForm] string From, [FromForm] string Body)
    {
        // From comes as "whatsapp:+201234567890"
        var phone = From?.Replace("whatsapp:", "").Replace("+2", "0") ?? "";

        var body = (Body ?? "").Trim();

        // Find the most recent sent reminder for this phone that hasn't been responded to
        var reminder = await _db.Reminders
            .Include(r => r.Booking)
            .Where(r => r.Phone.Contains(phone) || phone.Contains(r.Phone))
            .Where(r => r.Status == ReminderStatus.Sent)
            .OrderByDescending(r => r.SentAt)
            .FirstOrDefaultAsync();

        if (reminder == null)
        {
            return Ok(new { status = "no_pending_reminder" });
        }

        // Parse response: "1" or "confirm" → confirm, "2" or "cancel" → cancel
        var response = body.ToLower();
        var isConfirm = response == "1" || response.Contains("confirm") || response.Contains("تأكيد");
        var isCancel = response == "2" || response.Contains("cancel") || response.Contains("إلغاء") || response.Contains("الغاء");

        if (!isConfirm && !isCancel)
        {
            return Ok(new { status = "unrecognized_response" });
        }

        reminder.Status = isConfirm ? ReminderStatus.Confirmed : ReminderStatus.Cancelled;
        reminder.ResponseAt = DateTime.UtcNow;

        if (reminder.Booking != null)
        {
            reminder.Booking.ReminderStatus = isConfirm ? ReminderStatus.Confirmed : ReminderStatus.Cancelled;
            if (isConfirm && reminder.Booking.Status == BookingStatus.Pending)
            {
                reminder.Booking.Status = BookingStatus.Confirmed;
            }
            else if (isCancel)
            {
                reminder.Booking.Status = BookingStatus.Cancelled;
            }
        }

        await _db.SaveChangesAsync();
        return Ok(new { status = "ok", action = isConfirm ? "confirmed" : "cancelled" });
    }
}
