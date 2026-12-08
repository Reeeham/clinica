using Clinica.Domain.Entities;
using Clinica.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Clinica.Infrastructure.Data;

public class ClinicaDbContext : DbContext
{
    private readonly ITenantContext _tenant;

    public ClinicaDbContext(DbContextOptions<ClinicaDbContext> options, ITenantContext tenant) : base(options)
    {
        _tenant = tenant;
    }

    public DbSet<Clinic> Clinics => Set<Clinic>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<OpeningHours> OpeningHours => Set<OpeningHours>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Package> Packages => Set<Package>();
    public DbSet<PackageItem> PackageItems => Set<PackageItem>();
    public DbSet<Offer> Offers => Set<Offer>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Entitlement> Entitlements => Set<Entitlement>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<SessionRecord> SessionRecords => Set<SessionRecord>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Payout> Payouts => Set<Payout>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Reminder> Reminders => Set<Reminder>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        mb.Entity<Clinic>(e =>
        {
            e.HasIndex(c => c.Slug).IsUnique();
            e.Property(c => c.Palette).HasColumnType("text[]");
            e.Property(c => c.AmenitiesEn).HasColumnType("text[]");
            e.Property(c => c.AmenitiesAr).HasColumnType("text[]");
            e.Property(c => c.Specialties).HasColumnType("text[]");
        });

        mb.Entity<Branch>(e =>
        {
            e.HasIndex(b => new { b.ClinicId, b.NameEn }).IsUnique();
            e.HasQueryFilter(b => !_tenant.HasTenantScope || b.ClinicId == _tenant.TenantId);
        });

        mb.Entity<Room>(e =>
        {
            e.HasIndex(r => new { r.ClinicId, r.NameEn });
            e.Property(r => r.Supports).HasColumnType("text[]");
            e.HasQueryFilter(r => !_tenant.HasTenantScope || r.ClinicId == _tenant.TenantId);
        });

        mb.Entity<Employee>(e =>
        {
            e.HasIndex(em => new { em.ClinicId, em.Email }).IsUnique();
            e.Property(em => em.Specialties).HasColumnType("text[]");
            e.Property(em => em.Salary).HasColumnType("bigint");
            e.HasQueryFilter(em => !_tenant.HasTenantScope || em.ClinicId == _tenant.TenantId);
        });

        mb.Entity<Service>(e =>
        {
            e.HasIndex(s => new { s.ClinicId, s.Category });
            e.Property(s => s.Price).HasColumnType("bigint");
            e.HasQueryFilter(s => !_tenant.HasTenantScope || s.ClinicId == _tenant.TenantId);
        });

        mb.Entity<Package>(e =>
        {
            e.HasIndex(p => p.ClinicId);
            e.Property(p => p.Price).HasColumnType("bigint");
            e.Property(p => p.ListPrice).HasColumnType("bigint");
            e.HasQueryFilter(p => !_tenant.HasTenantScope || p.ClinicId == _tenant.TenantId);
        });

        mb.Entity<Offer>(e =>
        {
            e.HasIndex(o => new { o.ClinicId, o.Code }).IsUnique();
            e.Property(o => o.ScopeIds).HasColumnType("text[]");
            e.HasQueryFilter(o => !_tenant.HasTenantScope || o.ClinicId == _tenant.TenantId);
        });

        mb.Entity<Customer>(e =>
        {
            e.HasIndex(c => new { c.ClinicId, c.Phone }).IsUnique();
            e.HasIndex(c => c.BranchId);
            e.Property(c => c.Allergies).HasColumnType("text[]");
            e.Property(c => c.Conditions).HasColumnType("text[]");
            e.Property(c => c.Tags).HasColumnType("text[]");
            e.HasQueryFilter(c => !_tenant.HasTenantScope || c.ClinicId == _tenant.TenantId);
        });

        mb.Entity<Entitlement>(e =>
        {
            e.HasIndex(en => new { en.CustomerId, en.PackageId });
            e.Property(en => en.BalanceJson).HasColumnType("jsonb");
            e.HasQueryFilter(en => !_tenant.HasTenantScope || en.ClinicId == _tenant.TenantId);
        });

        mb.Entity<Booking>(e =>
        {
            e.HasIndex(b => new { b.ClinicId, b.Ref }).IsUnique();
            e.HasIndex(b => new { b.ClinicId, b.StartsAt });
            e.HasIndex(b => b.CustomerId);
            e.HasIndex(b => b.EmployeeId);
            e.HasIndex(b => b.BranchId);
            e.HasIndex(b => b.Status);
            e.Property(b => b.Price).HasColumnType("bigint");
            e.HasQueryFilter(b => !_tenant.HasTenantScope || b.ClinicId == _tenant.TenantId);
        });

        mb.Entity<SessionRecord>(e =>
        {
            e.HasIndex(sr => sr.BookingId).IsUnique();
            e.HasIndex(sr => sr.CustomerId);
            e.Property(sr => sr.Areas).HasColumnType("text[]");
            e.Property(sr => sr.ParametersJson).HasColumnType("jsonb");
            e.HasQueryFilter(sr => !_tenant.HasTenantScope || sr.ClinicId == _tenant.TenantId);
        });

        mb.Entity<Order>(e =>
        {
            e.HasIndex(o => new { o.ClinicId, o.Ref }).IsUnique();
            e.HasIndex(o => new { o.ClinicId, o.Status });
            e.Property(o => o.LinesJson).HasColumnType("jsonb");
            e.Property(o => o.Discount).HasColumnType("bigint");
            e.HasQueryFilter(o => !_tenant.HasTenantScope || o.ClinicId == _tenant.TenantId);
        });

        mb.Entity<Payment>(e =>
        {
            e.HasIndex(p => new { p.ClinicId, p.Ref }).IsUnique();
            e.HasIndex(p => new { p.ClinicId, p.PaidAt });
            e.HasIndex(p => p.OrderId);
            e.Property(p => p.Amount).HasColumnType("bigint");
            e.Property(p => p.PlatformFee).HasColumnType("bigint");
            e.Property(p => p.NetToClinic).HasColumnType("bigint");
            e.HasQueryFilter(p => !_tenant.HasTenantScope || p.ClinicId == _tenant.TenantId);
        });

        mb.Entity<Payout>(e =>
        {
            e.HasIndex(po => po.ClinicId);
            e.Property(po => po.Gross).HasColumnType("bigint");
            e.Property(po => po.Fees).HasColumnType("bigint");
            e.Property(po => po.Net).HasColumnType("bigint");
            e.HasQueryFilter(po => !_tenant.HasTenantScope || po.ClinicId == _tenant.TenantId);
        });

        mb.Entity<Review>(e =>
        {
            e.HasIndex(r => r.ClinicId);
            e.HasQueryFilter(r => !_tenant.HasTenantScope || r.ClinicId == _tenant.TenantId);
        });

        mb.Entity<Reminder>(e =>
        {
            e.HasIndex(r => r.ClinicId);
            e.HasIndex(r => r.BookingId).IsUnique();
            e.HasIndex(r => new { r.Status, r.SentAt });
            e.HasOne(r => r.Booking).WithMany().HasForeignKey(r => r.BookingId);
            e.HasOne(r => r.Customer).WithMany().HasForeignKey(r => r.CustomerId);
            e.HasQueryFilter(r => !_tenant.HasTenantScope || r.ClinicId == _tenant.TenantId);
        });

        mb.Entity<OpeningHours>(e =>
        {
            e.HasQueryFilter(h => !_tenant.HasTenantScope || h.ClinicId == _tenant.TenantId);
        });
    }
}
