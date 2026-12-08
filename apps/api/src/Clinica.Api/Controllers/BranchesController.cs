using Clinica.Application.DTOs;
using Clinica.Domain.Entities;
using Clinica.Infrastructure.Data;
using Clinica.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinica.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BranchesController : BaseController
{
    private readonly ClinicaDbContext _db;
    public BranchesController(ClinicaDbContext db, ITenantContext tenant) : base(tenant) => _db = db;

    [HttpGet]
    public async Task<ActionResult<object>> List([FromQuery] bool? active)
    {
        var q = _db.Branches
            .AsNoTracking()
            .Where(b => b.ClinicId == ClinicId);

        if (active.HasValue)
            q = q.Where(b => b.Active == active.Value);

        var branches = await q
            .OrderBy(b => b.NameEn)
            .Select(b => new BranchDto(
                b.Id, b.NameEn, b.NameAr,
                b.CityEn, b.CityAr, b.AreaEn, b.AreaAr,
                b.AddressEn, b.AddressAr, b.Phone,
                b.Lat, b.Lng, b.Active, b.CreatedAt,
                b.Customers.Count, b.Bookings.Count))
            .ToListAsync();

        return Ok(new { items = branches });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BranchDto>> GetById(Guid id)
    {
        var b = await _db.Branches
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id && b.ClinicId == ClinicId);
        if (b == null) return NotFound();

        var customerCount = await _db.Customers.CountAsync(c => c.BranchId == id);
        var bookingCount = await _db.Bookings.CountAsync(bk => bk.BranchId == id);

        return Ok(new BranchDto(
            b.Id, b.NameEn, b.NameAr,
            b.CityEn, b.CityAr, b.AreaEn, b.AreaAr,
            b.AddressEn, b.AddressAr, b.Phone,
            b.Lat, b.Lng, b.Active, b.CreatedAt,
            customerCount, bookingCount));
    }

    [HttpPost]
    public async Task<ActionResult<BranchDto>> Create([FromBody] CreateBranchDto dto)
    {
        var branch = new Branch
        {
            Id = Guid.NewGuid(),
            ClinicId = ClinicId,
            NameEn = dto.NameEn,
            NameAr = dto.NameAr,
            CityEn = dto.CityEn,
            CityAr = dto.CityAr,
            AreaEn = dto.AreaEn,
            AreaAr = dto.AreaAr,
            AddressEn = dto.AddressEn,
            AddressAr = dto.AddressAr,
            Phone = dto.Phone,
            Lat = dto.Lat ?? 0,
            Lng = dto.Lng ?? 0,
            Active = true,
            CreatedAt = DateTime.UtcNow,
        };

        _db.Branches.Add(branch);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = branch.Id }, new BranchDto(
            branch.Id, branch.NameEn, branch.NameAr,
            branch.CityEn, branch.CityAr, branch.AreaEn, branch.AreaAr,
            branch.AddressEn, branch.AddressAr, branch.Phone,
            branch.Lat, branch.Lng, branch.Active, branch.CreatedAt,
            0, 0));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BranchDto>> Update(Guid id, [FromBody] UpdateBranchDto dto)
    {
        var b = await _db.Branches.FirstOrDefaultAsync(b => b.Id == id && b.ClinicId == ClinicId);
        if (b == null) return NotFound();

        if (dto.NameEn != null) b.NameEn = dto.NameEn;
        if (dto.NameAr != null) b.NameAr = dto.NameAr;
        if (dto.CityEn != null) b.CityEn = dto.CityEn;
        if (dto.CityAr != null) b.CityAr = dto.CityAr;
        if (dto.AreaEn != null) b.AreaEn = dto.AreaEn;
        if (dto.AreaAr != null) b.AreaAr = dto.AreaAr;
        if (dto.AddressEn != null) b.AddressEn = dto.AddressEn;
        if (dto.AddressAr != null) b.AddressAr = dto.AddressAr;
        if (dto.Phone != null) b.Phone = dto.Phone;
        if (dto.Lat.HasValue) b.Lat = dto.Lat.Value;
        if (dto.Lng.HasValue) b.Lng = dto.Lng.Value;
        if (dto.Active.HasValue) b.Active = dto.Active.Value;

        await _db.SaveChangesAsync();

        return Ok(new BranchDto(
            b.Id, b.NameEn, b.NameAr,
            b.CityEn, b.CityAr, b.AreaEn, b.AreaAr,
            b.AddressEn, b.AddressAr, b.Phone,
            b.Lat, b.Lng, b.Active, b.CreatedAt,
            0, 0));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var b = await _db.Branches.FirstOrDefaultAsync(b => b.Id == id && b.ClinicId == ClinicId);
        if (b == null) return NotFound();

        // Detach clients/bookings instead of hard-deleting the branch record.
        var hasClients = await _db.Customers.AnyAsync(c => c.BranchId == id);
        var hasBookings = await _db.Bookings.AnyAsync(bk => bk.BranchId == id);
        if (hasClients || hasBookings)
            return BadRequest(new { error = "Cannot delete a branch that has clients or bookings. Deactivate it instead, or reassign its clients first." });

        _db.Branches.Remove(b);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
