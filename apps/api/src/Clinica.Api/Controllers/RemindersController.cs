using Clinica.Domain.Enums;
using Clinica.Infrastructure.Data;
using Clinica.Infrastructure.Services;
using Clinica.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinica.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/reminders")]
public class RemindersController : BaseController
{
    private readonly ClinicaDbContext _db;
    private readonly ReminderDispatcher _dispatcher;

    public RemindersController(ClinicaDbContext db, ReminderDispatcher dispatcher, ITenantContext tenant) : base(tenant)
    {
        _db = db;
        _dispatcher = dispatcher;
    }

    /// <summary>
    /// Manually trigger reminder dispatch (for "Send now" button or testing).
    /// </summary>
    [HttpPost("dispatch")]
    public async Task<ActionResult> Dispatch()
    {
        var (sent, skipped, failed) = await _dispatcher.DispatchRemindersAsync();
        return Ok(new { sent, skipped, failed });
    }

    /// <summary>
    /// Get reminder settings for the current clinic.
    /// </summary>
    [HttpGet("settings")]
    public async Task<ActionResult<object>> GetSettings()
    {
        var clinic = await _db.Clinics.FirstOrDefaultAsync(c => c.Id == ClinicId);
        if (clinic == null) return NotFound();

        return Ok(new
        {
            clinic.RemindersEnabled,
            clinic.ReminderHour,
            clinic.ReminderTemplateEn,
            clinic.ReminderTemplateAr,
        });
    }

    /// <summary>
    /// Update reminder settings for the current clinic.
    /// </summary>
    [HttpPut("settings")]
    public async Task<ActionResult> UpdateSettings([FromBody] UpdateReminderSettingsDto dto)
    {
        var clinic = await _db.Clinics.FirstOrDefaultAsync(c => c.Id == ClinicId);
        if (clinic == null) return NotFound();

        clinic.RemindersEnabled = dto.RemindersEnabled;
        clinic.ReminderHour = dto.ReminderHour;
        if (!string.IsNullOrEmpty(dto.ReminderTemplateEn))
            clinic.ReminderTemplateEn = dto.ReminderTemplateEn;
        if (!string.IsNullOrEmpty(dto.ReminderTemplateAr))
            clinic.ReminderTemplateAr = dto.ReminderTemplateAr;

        await _db.SaveChangesAsync();
        return Ok(new { ok = true });
    }

    /// <summary>
    /// List recent reminders for the current clinic.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<object>> List([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.Reminders
            .AsNoTracking()
            .Where(r => r.ClinicId == ClinicId);

        var total = await q.CountAsync();
        var items = await q
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new
            {
                r.Id,
                r.BookingId,
                r.CustomerId,
                r.Phone,
                r.Status,
                r.SentAt,
                r.ResponseAt,
                r.CreatedAt,
            })
            .ToListAsync();

        return Ok(new { items, total, page, pageSize });
    }
}

public record UpdateReminderSettingsDto(
    bool RemindersEnabled,
    int ReminderHour,
    string? ReminderTemplateEn,
    string? ReminderTemplateAr);
