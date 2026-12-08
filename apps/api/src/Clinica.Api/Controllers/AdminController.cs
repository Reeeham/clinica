using Clinica.Domain.Enums;
using Clinica.Infrastructure.Data;
using Clinica.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinica.Api.Controllers;

/// <summary>
/// Super admin endpoints for managing all clinics on the platform.
/// </summary>
[ApiController]
[Authorize(Roles = "super_admin")]
[Route("api/admin")]
public class AdminController : BaseController
{
    private readonly ClinicaDbContext _db;

    public AdminController(ClinicaDbContext db, ITenantContext tenant) : base(tenant) => _db = db;

    [HttpGet("clinics")]
    public async Task<ActionResult<object>> ListClinics([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.Clinics.AsNoTracking();

        if (!string.IsNullOrEmpty(search))
        {
            var s = search.ToLower();
            q = q.Where(c => c.NameEn.ToLower().Contains(s) || c.NameAr.Contains(search) || c.Slug.ToLower().Contains(s));
        }

        var total = await q.CountAsync();
        var items = await q
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new
            {
                c.Id,
                c.Slug,
                c.NameEn,
                c.NameAr,
                c.CityEn,
                c.CityAr,
                c.AreaEn,
                c.AreaAr,
                c.Phone,
                c.Whatsapp,
                c.Verified,
                c.Plan,
                c.Rating,
                c.ReviewCount,
                c.CreatedAt,
                ownerCount = c.Employees.Count(e => e.Role == EmployeeRole.Owner),
                customerCount = c.Customers.Count,
                bookingCount = c.Bookings.Count,
            })
            .ToListAsync();

        return Ok(new { items, total, page, pageSize });
    }

    [HttpGet("clinics/{id}")]
    public async Task<ActionResult<object>> GetClinic(Guid id)
    {
        var clinic = await _db.Clinics
            .AsNoTracking()
            .Include(c => c.Hours)
            .Include(c => c.Rooms)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (clinic == null) return NotFound();

        return Ok(new
        {
            clinic.Id,
            clinic.Slug,
            clinic.NameEn, clinic.NameAr,
            clinic.TaglineEn, clinic.TaglineAr,
            clinic.AboutEn, clinic.AboutAr,
            clinic.CityEn, clinic.CityAr,
            clinic.AreaEn, clinic.AreaAr,
            clinic.AddressEn, clinic.AddressAr,
            clinic.Phone, clinic.Whatsapp,
            clinic.Rating, clinic.ReviewCount, clinic.Verified,
            clinic.Palette,
            clinic.Specialties,
            clinic.Plan,
            clinic.RemindersEnabled,
            clinic.ReminderHour,
            hours = clinic.Hours.OrderBy(h => h.Day).Select(h => new { h.Day, h.Open, h.Close }),
            rooms = clinic.Rooms.Select(r => new { r.Id, r.NameEn, r.NameAr, r.Supports }),
        });
    }
}
