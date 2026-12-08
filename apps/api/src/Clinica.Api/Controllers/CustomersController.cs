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
public class CustomersController : BaseController
{
    private readonly ClinicaDbContext _db;
    public CustomersController(ClinicaDbContext db, ITenantContext tenant) : base(tenant) => _db = db;

    [HttpGet]
    public async Task<ActionResult<object>> List(
        [FromQuery] string? search,
        [FromQuery] string? source,
        [FromQuery] string? status,
        [FromQuery] string? filter,
        [FromQuery] Guid? branchId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var q = _db.Customers.Where(c => c.ClinicId == ClinicId);

        if (!string.IsNullOrEmpty(search))
        {
            var term = search.ToLower();
            q = q.Where(c =>
                c.NameEn.ToLower().Contains(term) ||
                c.NameAr.Contains(search) ||
                c.Phone.Contains(search) ||
                (c.Email != null && c.Email.ToLower().Contains(term)));
        }

        if (!string.IsNullOrEmpty(source) && Enum.TryParse<CustomerSource>(source, true, out var src))
            q = q.Where(c => c.Source == src);

        // Status filter: "active" (default), "inactive", "all"
        if (status == "all")
            q = q.Where(c => true);
        else if (status == "inactive")
            q = q.Where(c => !c.Active);
        else
            q = q.Where(c => c.Active);

        // Additional filters
        if (filter == "new")
            q = q.Where(c => c.CreatedAt >= DateTime.UtcNow.AddDays(-30));
        else if (filter == "lapsed")
            q = q.Where(c => !c.Active);

        if (branchId.HasValue)
            q = q.Where(c => c.BranchId == branchId);

        var total = await q.CountAsync();
        var projected = await q
            .AsNoTracking()
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new
            {
                c.Id, c.NameEn, c.NameAr, c.Phone, c.Email,
                c.Gender, c.BirthDate, c.SkinType,
                c.Allergies, c.Conditions, c.Notes,
                c.Tags, c.Source, c.MarketingOptIn,
                c.Active, c.CreatedAt, c.Color, c.Initials,
                c.BranchId,
                branchNameEn = c.Branch != null ? c.Branch.NameEn : null,
                branchNameAr = c.Branch != null ? c.Branch.NameAr : null,
                visits = c.Bookings.Count(b => b.Status == BookingStatus.Completed),
                lastVisit = c.Bookings
                    .Where(b => b.Status == BookingStatus.Completed)
                    .Max(b => (DateTime?)b.StartsAt),
                nextVisit = c.Bookings
                    .Where(b => (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Pending)
                        && b.StartsAt > DateTime.UtcNow)
                    .Min(b => (DateTime?)b.StartsAt),
                lifetimeValue = c.Bookings
                    .Where(b => b.Status == BookingStatus.Completed)
                    .Sum(b => b.Price),
                activePackages = c.Entitlements.Count(e => e.Status == EntitlementStatus.Active),
            })
            .ToListAsync();

        var items = projected.Select(x => new
        {
            x.Id, x.NameEn, x.NameAr, x.Phone, x.Email,
            x.Gender, x.BirthDate, x.SkinType,
            x.Allergies, x.Conditions, x.Notes,
            x.Tags, x.Source, x.MarketingOptIn,
            x.Active, x.CreatedAt, x.Color, x.Initials,
            x.BranchId, x.branchNameEn, x.branchNameAr,
            x.visits,
            lastVisit = x.lastVisit?.ToString("yyyy-MM-ddTHH:mm:ssZ"),
            nextVisit = x.nextVisit?.ToString("yyyy-MM-ddTHH:mm:ssZ"),
            x.lifetimeValue,
            x.activePackages,
        }).ToList();

        return Ok(new { items, total, page, pageSize });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetById(Guid id)
    {
        var c = await _db.Customers
            .AsNoTracking()
            .Include(c => c.Branch)
            .Include(c => c.Bookings)
                .ThenInclude(b => b.Employee)
            .Include(c => c.Bookings)
                .ThenInclude(b => b.Service)
            .Include(c => c.Entitlements)
                .ThenInclude(e => e.Package)
                    .ThenInclude(p => p.Items)
                        .ThenInclude(i => i.Service)
            .FirstOrDefaultAsync(c => c.Id == id && c.ClinicId == ClinicId);
        if (c == null) return NotFound();

        var completedBookings = c.Bookings.Where(b => b.Status == BookingStatus.Completed).ToList();
        var visits = completedBookings.Count;
        var lastVisit = completedBookings.Max(b => (DateTime?)b.StartsAt);
        var nextVisit = c.Bookings
            .Where(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Pending)
            .Min(b => (DateTime?)b.StartsAt);
        var noShows = c.Bookings.Count(b => b.Status == BookingStatus.NoShow);
        var activePackages = c.Entitlements.Count(e => e.Status == EntitlementStatus.Active);
        var lifetimeValue = completedBookings.Sum(b => b.Price);

        return Ok(new
        {
            customer = new CustomerDto(
                c.Id, c.NameEn, c.NameAr, c.Phone, c.Email,
                c.Gender, c.BirthDate, c.SkinType,
                c.Allergies, c.Conditions, c.Notes,
                c.Tags, c.Source, c.MarketingOptIn,
                c.Active, c.CreatedAt, c.Color, c.Initials,
                c.BranchId, c.Branch?.NameEn, c.Branch?.NameAr),
            stats = new
            {
                visits,
                lastVisit,
                nextVisit,
                noShows,
                activePackages,
                lifetimeValue,
            },
            bookings = c.Bookings
                .OrderByDescending(b => b.StartsAt)
                .Select(b => new
                {
                    b.Id, b.Ref, b.CustomerId, b.EmployeeId, b.RoomId,
                    b.ServiceId, b.EntitlementId, b.StartsAt, b.EndsAt,
                    b.Status, b.Channel, b.Price, b.Notes,
                    b.SessionNumber, b.SessionTotal, b.CreatedAt,
                    employeeNameEn = b.Employee?.NameEn,
                    employeeNameAr = b.Employee?.NameAr,
                    serviceNameEn = b.Service?.NameEn,
                    serviceNameAr = b.Service?.NameAr,
                }),
            entitlements = c.Entitlements.Select(e =>
            {
                var balance = JsonSerializer.Deserialize<List<JsonElement>>(e.BalanceJson) ?? new();
                var itemMap = e.Package.Items.ToDictionary(i => i.ServiceId);
                var balanceItems = balance.Select(b =>
                {
                    var sid = b.TryGetProperty("serviceId", out var s) ? s.GetGuid() : Guid.Empty;
                    itemMap.TryGetValue(sid, out var item);
                    return new
                    {
                        serviceId = sid,
                        serviceNameEn = item?.Service?.NameEn ?? "Unknown",
                        serviceNameAr = item?.Service?.NameAr ?? "غير معروف",
                        remaining = b.TryGetProperty("remaining", out var rem) ? rem.GetInt32() : 0,
                        total = item?.Sessions ?? 0,
                    };
                }).ToList();
                return new
                {
                    e.Id,
                    e.PackageId,
                    packageEn = e.Package?.NameEn ?? "Unknown",
                    packageAr = e.Package?.NameAr ?? "غير معروف",
                    e.Status,
                    e.PurchasedAt,
                    e.ExpiresAt,
                    balance = balanceItems,
                };
            }),
        });
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create([FromBody] CreateCustomerDto dto)
    {
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            ClinicId = ClinicId,
            BranchId = dto.BranchId,
            NameEn = dto.NameEn,
            NameAr = dto.NameAr,
            Phone = dto.Phone,
            Email = dto.Email,
            Gender = dto.Gender ?? "female",
            BirthDate = dto.BirthDate,
            SkinType = dto.SkinType,
            Allergies = dto.Allergies ?? [],
            Conditions = dto.Conditions ?? [],
            Notes = dto.Notes,
            Tags = dto.Tags ?? [],
            Source = dto.Source,
            MarketingOptIn = dto.MarketingOptIn,
            Active = true,
            Color = dto.Color ?? "#7A2F5F",
            Initials = dto.Initials ?? dto.NameEn[..2].ToUpper(),
            CreatedAt = DateTime.UtcNow,
        };

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, new CustomerDto(
            customer.Id, customer.NameEn, customer.NameAr, customer.Phone, customer.Email,
            customer.Gender, customer.BirthDate, customer.SkinType,
            customer.Allergies, customer.Conditions, customer.Notes,
            customer.Tags, customer.Source, customer.MarketingOptIn,
            customer.Active, customer.CreatedAt, customer.Color, customer.Initials,
            customer.BranchId, null, null));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CustomerDto>> Update(Guid id, [FromBody] UpdateCustomerDto dto)
    {
        var c = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id && c.ClinicId == ClinicId);
        if (c == null) return NotFound();

        if (dto.NameEn != null) c.NameEn = dto.NameEn;
        if (dto.NameAr != null) c.NameAr = dto.NameAr;
        if (dto.Phone != null) c.Phone = dto.Phone;
        if (dto.Email != null) c.Email = dto.Email;
        if (dto.Notes != null) c.Notes = dto.Notes;
        if (dto.Tags != null) c.Tags = dto.Tags;
        if (dto.MarketingOptIn.HasValue) c.MarketingOptIn = dto.MarketingOptIn.Value;
        if (dto.BranchId.HasValue) c.BranchId = dto.BranchId;

        await _db.SaveChangesAsync();

        return Ok(new CustomerDto(
            c.Id, c.NameEn, c.NameAr, c.Phone, c.Email,
            c.Gender, c.BirthDate, c.SkinType,
            c.Allergies, c.Conditions, c.Notes,
            c.Tags, c.Source, c.MarketingOptIn,
            c.Active, c.CreatedAt, c.Color, c.Initials,
            c.BranchId, null, null));
    }

    [HttpPost("{id}/deactivate")]
    public async Task<ActionResult> Deactivate(Guid id)
    {
        var c = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id && c.ClinicId == ClinicId);
        if (c == null) return NotFound();
        c.Active = false;
        c.DeactivatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id}/activate")]
    public async Task<ActionResult> Activate(Guid id)
    {
        var c = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id && c.ClinicId == ClinicId);
        if (c == null) return NotFound();
        c.Active = true;
        c.DeactivatedAt = null;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("purchase-package")]
    public async Task<ActionResult> PurchasePackage([FromBody] PurchasePackageDto dto)
    {
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == dto.CustomerId && c.ClinicId == ClinicId);
        if (customer == null) return NotFound(new { error = "Customer not found" });

        var pkg = await _db.Packages
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.Id == dto.PackageId && p.ClinicId == ClinicId);
        if (pkg == null) return NotFound(new { error = "Package not found" });

        var balance = pkg.Items.Select(i => new { serviceId = i.ServiceId, remaining = i.Sessions }).ToList();
        var entitlement = new Entitlement
        {
            Id = Guid.NewGuid(),
            ClinicId = ClinicId,
            CustomerId = dto.CustomerId,
            PackageId = pkg.Id,
            PurchasedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(pkg.ValidityDays),
            Status = EntitlementStatus.Active,
            BalanceJson = JsonSerializer.Serialize(balance),
        };

        pkg.SoldCount++;

        _db.Entitlements.Add(entitlement);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            entitlementId = entitlement.Id,
            packageId = pkg.Id,
            packageEn = pkg.NameEn,
            packageAr = pkg.NameAr,
            expiresAt = entitlement.ExpiresAt,
            balance,
        });
    }
}
