using Clinica.Application.DTOs;
using Clinica.Domain.Entities;
using Clinica.Domain.Enums;
using Clinica.Infrastructure.Data;
using Clinica.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Clinica.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BookingsController : BaseController
{
    private readonly ClinicaDbContext _db;
    public BookingsController(ClinicaDbContext db, ITenantContext tenant) : base(tenant) => _db = db;

    [HttpGet]
    public async Task<ActionResult<object>> List(
        [FromQuery] DateTime? date,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? status,
        [FromQuery] Guid? employeeId,
        [FromQuery] Guid? customerId,
        [FromQuery] Guid? branchId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var q = _db.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Employee)
            .Include(b => b.Service)
            .Include(b => b.Room)
            .Include(b => b.Branch)
            .Where(b => b.ClinicId == ClinicId)
            .AsQueryable();

        if (date.HasValue)
            q = q.Where(b => b.StartsAt.Date == date.Value.Date);
        if (from.HasValue)
            q = q.Where(b => b.StartsAt >= from.Value);
        if (to.HasValue)
            q = q.Where(b => b.StartsAt <= to.Value);
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<BookingStatus>(status, true, out var st))
            q = q.Where(b => b.Status == st);
        if (employeeId.HasValue)
            q = q.Where(b => b.EmployeeId == employeeId);
        if (customerId.HasValue)
            q = q.Where(b => b.CustomerId == customerId);
        if (branchId.HasValue)
            q = q.Where(b => b.BranchId == branchId);
        if (!string.IsNullOrEmpty(search))
        {
            var term = search.ToLower();
            q = q.Where(b =>
                b.Ref.ToLower().Contains(term) ||
                b.Customer.NameEn.ToLower().Contains(term) ||
                b.Customer.NameAr.Contains(search) ||
                b.Customer.Phone.Contains(search) ||
                b.Service.NameEn.ToLower().Contains(term) ||
                b.Service.NameAr.Contains(search));
        }

        var total = await q.CountAsync();
        var items = await q
            .OrderByDescending(b => b.StartsAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BookingDto(
                b.Id, b.Ref, b.CustomerId, b.EmployeeId, b.RoomId,
                b.ServiceId, b.EntitlementId, b.StartsAt, b.EndsAt,
                b.Status, b.Channel, b.Price, b.Notes,
                b.SessionNumber, b.SessionTotal, b.CreatedAt,
                b.BranchId, b.Branch != null ? b.Branch.NameEn : null, b.Branch != null ? b.Branch.NameAr : null))
            .ToListAsync();

        return Ok(new { items, total, page, pageSize });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookingDto>> GetById(Guid id)
    {
        var b = await _db.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Employee)
            .Include(b => b.Service)
            .Include(b => b.Room)
            .Include(b => b.Branch)
            .FirstOrDefaultAsync(b => b.Id == id && b.ClinicId == ClinicId);
        if (b == null) return NotFound();
        return Ok(new BookingDto(
            b.Id, b.Ref, b.CustomerId, b.EmployeeId, b.RoomId,
            b.ServiceId, b.EntitlementId, b.StartsAt, b.EndsAt,
            b.Status, b.Channel, b.Price, b.Notes,
            b.SessionNumber, b.SessionTotal, b.CreatedAt,
            b.BranchId, b.Branch?.NameEn, b.Branch?.NameAr));
    }

    [HttpPost]
    public async Task<ActionResult<BookingDto>> Create([FromBody] CreateBookingDto dto)
    {
        var service = await _db.Services.FirstOrDefaultAsync(s => s.Id == dto.ServiceId);
        if (service == null || service.ClinicId != ClinicId)
            return BadRequest(new { error = "Invalid service" });

        var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == dto.EmployeeId);
        if (employee == null || employee.ClinicId != ClinicId)
            return BadRequest(new { error = "Invalid employee" });

        var room = await _db.Rooms.FirstOrDefaultAsync(r => r.Id == dto.RoomId);
        if (room == null || room.ClinicId != ClinicId)
            return BadRequest(new { error = "Invalid room" });

        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == dto.CustomerId);
        if (customer == null || customer.ClinicId != ClinicId)
            return BadRequest(new { error = "Invalid customer" });

        Entitlement? entitlement = null;
        int? sessionNumber = null;
        int? sessionTotal = null;

        if (dto.UseEntitlement && dto.EntitlementId.HasValue)
        {
            entitlement = await _db.Entitlements
                .Include(e => e.Package)
                    .ThenInclude(p => p.Items)
                .FirstOrDefaultAsync(e => e.Id == dto.EntitlementId.Value
                    && e.CustomerId == dto.CustomerId
                    && e.ClinicId == ClinicId
                    && e.Status == EntitlementStatus.Active);

            if (entitlement == null)
                return BadRequest(new { error = "Invalid or inactive entitlement" });

            var balance = JsonSerializer.Deserialize<List<JsonElement>>(entitlement.BalanceJson) ?? new();
            var balItem = balance.FirstOrDefault(b =>
                b.TryGetProperty("serviceId", out var sid) && sid.GetGuid() == dto.ServiceId);
            if (balItem.ValueKind == JsonValueKind.Undefined)
                return BadRequest(new { error = "This package does not include the selected service" });

            var remaining = balItem.TryGetProperty("remaining", out var rem) ? rem.GetInt32() : 0;
            if (remaining <= 0)
                return BadRequest(new { error = "No remaining sessions for this service in the package" });

            var pkgItem = entitlement.Package.Items.FirstOrDefault(i => i.ServiceId == dto.ServiceId);
            sessionTotal = pkgItem?.Sessions ?? 0;
            sessionNumber = sessionTotal - remaining + 1;
        }

        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            Ref = $"NA-{DateTime.UtcNow:yyMMddHHmmss}",
            ClinicId = ClinicId,
            BranchId = dto.BranchId,
            CustomerId = dto.CustomerId,
            EmployeeId = dto.EmployeeId,
            RoomId = dto.RoomId,
            ServiceId = dto.ServiceId,
            EntitlementId = entitlement?.Id,
            StartsAt = dto.StartsAt,
            EndsAt = dto.StartsAt.AddMinutes(service.DurationMin),
            Status = BookingStatus.Pending,
            Channel = dto.Channel,
            Price = entitlement != null ? 0 : service.Price,
            Notes = dto.Notes,
            SessionNumber = sessionNumber,
            SessionTotal = sessionTotal,
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, new BookingDto(
            booking.Id, booking.Ref, booking.CustomerId, booking.EmployeeId,
            booking.RoomId, booking.ServiceId, booking.EntitlementId,
            booking.StartsAt, booking.EndsAt, booking.Status, booking.Channel,
            booking.Price, booking.Notes, booking.SessionNumber, booking.SessionTotal,
            booking.CreatedAt, booking.BranchId, null, null));
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusDto dto)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == id && b.ClinicId == ClinicId);
        if (booking == null) return NotFound();

        var wasCompleted = booking.Status == BookingStatus.Completed;
        booking.Status = dto.Status;

        if (dto.Status == BookingStatus.Completed && !wasCompleted && booking.EntitlementId.HasValue)
        {
            var entitlement = await _db.Entitlements
                .FirstOrDefaultAsync(e => e.Id == booking.EntitlementId.Value && e.ClinicId == ClinicId);
            if (entitlement != null)
            {
                var balance = JsonSerializer.Deserialize<List<JsonElement>>(entitlement.BalanceJson) ?? new();
                var updated = balance.Select(b =>
                {
                    if (b.TryGetProperty("serviceId", out var sid) && sid.GetGuid() == booking.ServiceId
                        && b.TryGetProperty("remaining", out var rem) && rem.GetInt32() > 0)
                    {
                        return (serviceId: sid.GetGuid(), remaining: rem.GetInt32() - 1);
                    }
                    return (serviceId: b.TryGetProperty("serviceId", out var s2) ? s2.GetGuid() : Guid.Empty,
                            remaining: b.TryGetProperty("remaining", out var r2) ? r2.GetInt32() : 0);
                }).ToList();
                entitlement.BalanceJson = JsonSerializer.Serialize(updated.Select(x => new { x.serviceId, x.remaining }));
            }
        }

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == id && b.ClinicId == ClinicId);
        if (booking == null) return NotFound();
        _db.Bookings.Remove(booking);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
