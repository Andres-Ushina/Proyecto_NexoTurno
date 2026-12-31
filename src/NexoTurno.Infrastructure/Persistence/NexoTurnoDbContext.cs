using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using NexoTurno.Application.Tenancy;
using NexoTurno.Domain.Entities;
using NexoTurno.Domain.Enums;
using NexoTurno.Infrastructure.Identity;

namespace NexoTurno.Infrastructure.Persistence;

public sealed class NexoTurnoDbContext(
    DbContextOptions<NexoTurnoDbContext> options,
    ITenantContext tenantContext)
    : IdentityDbContext<ApplicationUser, IdentityRole, string>(options)
{
    private readonly ITenantContext _tenantContext = tenantContext;
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmployeeService> EmployeeServices => Set<EmployeeService>();
    public DbSet<Resource> Resources => Set<Resource>();
    public DbSet<TenantBusinessHour> TenantBusinessHours => Set<TenantBusinessHour>();
    public DbSet<EmployeeWorkingHour> EmployeeWorkingHours => Set<EmployeeWorkingHour>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<TenantMembership> TenantMemberships => Set<TenantMembership>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureTenant(modelBuilder);
        ConfigureCustomer(modelBuilder);
        ConfigureServiceCategory(modelBuilder);
        ConfigureService(modelBuilder);
        ConfigureEmployee(modelBuilder);
        ConfigureEmployeeService(modelBuilder);
        ConfigureResource(modelBuilder);
        ConfigureTenantBusinessHour(modelBuilder);
        ConfigureEmployeeWorkingHour(modelBuilder);
        ConfigureBooking(modelBuilder);
        ConfigureTenantMembership(modelBuilder);

        modelBuilder.Entity<Tenant>().HasQueryFilter(x =>
            (!_tenantContext.TenantId.HasValue && _tenantContext.IsPlatformAdmin) ||
            (_tenantContext.TenantId.HasValue && x.Id == _tenantContext.TenantId.Value));
        modelBuilder.Entity<Customer>().HasQueryFilter(x =>
            (!_tenantContext.TenantId.HasValue && _tenantContext.IsPlatformAdmin) ||
            (_tenantContext.TenantId.HasValue && x.TenantId == _tenantContext.TenantId.Value));
        modelBuilder.Entity<ServiceCategory>().HasQueryFilter(x =>
            (!_tenantContext.TenantId.HasValue && _tenantContext.IsPlatformAdmin) ||
            (_tenantContext.TenantId.HasValue && x.TenantId == _tenantContext.TenantId.Value));
        modelBuilder.Entity<Service>().HasQueryFilter(x =>
            (!_tenantContext.TenantId.HasValue && _tenantContext.IsPlatformAdmin) ||
            (_tenantContext.TenantId.HasValue && x.TenantId == _tenantContext.TenantId.Value));
        modelBuilder.Entity<Employee>().HasQueryFilter(x =>
            (!_tenantContext.TenantId.HasValue && _tenantContext.IsPlatformAdmin) ||
            (_tenantContext.TenantId.HasValue && x.TenantId == _tenantContext.TenantId.Value));
        modelBuilder.Entity<EmployeeService>().HasQueryFilter(x =>
            (!_tenantContext.TenantId.HasValue && _tenantContext.IsPlatformAdmin) ||
            (_tenantContext.TenantId.HasValue && x.TenantId == _tenantContext.TenantId.Value));
        modelBuilder.Entity<Resource>().HasQueryFilter(x =>
            (!_tenantContext.TenantId.HasValue && _tenantContext.IsPlatformAdmin) ||
            (_tenantContext.TenantId.HasValue && x.TenantId == _tenantContext.TenantId.Value));
        modelBuilder.Entity<TenantBusinessHour>().HasQueryFilter(x =>
            (!_tenantContext.TenantId.HasValue && _tenantContext.IsPlatformAdmin) ||
            (_tenantContext.TenantId.HasValue && x.TenantId == _tenantContext.TenantId.Value));
        modelBuilder.Entity<EmployeeWorkingHour>().HasQueryFilter(x =>
            (!_tenantContext.TenantId.HasValue && _tenantContext.IsPlatformAdmin) ||
            (_tenantContext.TenantId.HasValue && x.TenantId == _tenantContext.TenantId.Value));
        modelBuilder.Entity<Booking>().HasQueryFilter(x =>
            (!_tenantContext.TenantId.HasValue && _tenantContext.IsPlatformAdmin) ||
            (_tenantContext.TenantId.HasValue && x.TenantId == _tenantContext.TenantId.Value));
        modelBuilder.Entity<TenantMembership>().HasQueryFilter(x =>
            (!_tenantContext.TenantId.HasValue && _tenantContext.IsPlatformAdmin) ||
            (_tenantContext.TenantId.HasValue && x.TenantId == _tenantContext.TenantId.Value));
    }

    private static void ConfigureTenant(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Tenant>();
        entity.ToTable("Tenants");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Name).IsRequired().HasMaxLength(160);
        entity.Property(x => x.Slug).IsRequired().HasMaxLength(80);
        entity.Property(x => x.BusinessType).HasConversion<string>().HasMaxLength(32)
            .HasDefaultValue(TenantBusinessType.Other);
        entity.Property(x => x.ContactEmail).HasMaxLength(320);
        entity.Property(x => x.ContactPhone).HasMaxLength(40);
        entity.Property(x => x.TimeZoneId).IsRequired().HasMaxLength(100);
        entity.HasIndex(x => x.Slug).IsUnique();
    }

    private static void ConfigureCustomer(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Customer>();
        entity.ToTable("Customers");
        entity.HasKey(x => x.Id);
        entity.HasAlternateKey(x => new { x.TenantId, x.Id });
        entity.Property(x => x.DisplayName).IsRequired().HasMaxLength(160);
        entity.Property(x => x.Email).HasMaxLength(320);
        entity.Property(x => x.Phone).HasMaxLength(40);
        entity.HasIndex(x => new { x.TenantId, x.DisplayName });
        entity.HasIndex(x => x.UserId);
        entity.HasIndex(x => new { x.TenantId, x.UserId }).IsUnique()
            .HasFilter("\"UserId\" IS NOT NULL");
        entity.HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne(x => x.Tenant).WithMany(x => x.Customers)
            .HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureServiceCategory(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<ServiceCategory>();
        entity.ToTable("ServiceCategories");
        entity.HasKey(x => x.Id);
        entity.HasAlternateKey(x => new { x.TenantId, x.Id });
        entity.Property(x => x.Name).IsRequired().HasMaxLength(100);
        entity.HasIndex(x => new { x.TenantId, x.Name }).IsUnique();
        entity.HasOne(x => x.Tenant).WithMany(x => x.ServiceCategories)
            .HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureService(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Service>();
        entity.ToTable("Services", table =>
        {
            table.HasCheckConstraint("CK_Services_Price_NonNegative", "\"Price\" >= 0");
            table.HasCheckConstraint("CK_Services_Duration_Positive", "\"DurationMinutes\" > 0");
        });
        entity.HasKey(x => x.Id);
        entity.HasAlternateKey(x => new { x.TenantId, x.Id });
        entity.Property(x => x.Name).IsRequired().HasMaxLength(160);
        entity.Property(x => x.Description).HasMaxLength(1000);
        entity.Property(x => x.Price).HasPrecision(12, 2);
        entity.HasIndex(x => new { x.TenantId, x.Name });
        entity.HasOne(x => x.Tenant).WithMany(x => x.Services)
            .HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.Category).WithMany(x => x.Services)
            .HasForeignKey(x => new { x.TenantId, x.CategoryId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureEmployee(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Employee>();
        entity.ToTable("Employees");
        entity.HasKey(x => x.Id);
        entity.HasAlternateKey(x => new { x.TenantId, x.Id });
        entity.Property(x => x.FullName).IsRequired().HasMaxLength(160);
        entity.Property(x => x.Email).HasMaxLength(320);
        entity.HasIndex(x => new { x.TenantId, x.FullName });
        entity.HasIndex(x => x.UserId);
        entity.HasIndex(x => new { x.TenantId, x.UserId }).IsUnique()
            .HasFilter("\"UserId\" IS NOT NULL");
        entity.HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne(x => x.Tenant).WithMany(x => x.Employees)
            .HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureEmployeeService(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<EmployeeService>();
        entity.ToTable("EmployeeServices");
        entity.HasKey(x => new { x.TenantId, x.EmployeeId, x.ServiceId });
        entity.HasOne(x => x.Tenant).WithMany()
            .HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.Employee).WithMany(x => x.EmployeeServices)
            .HasForeignKey(x => new { x.TenantId, x.EmployeeId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.Service).WithMany(x => x.EmployeeServices)
            .HasForeignKey(x => new { x.TenantId, x.ServiceId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureResource(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Resource>();
        entity.ToTable("Resources", table =>
            table.HasCheckConstraint("CK_Resources_Capacity_Positive", "\"Capacity\" > 0"));
        entity.HasKey(x => x.Id);
        entity.HasAlternateKey(x => new { x.TenantId, x.Id });
        entity.Property(x => x.Name).IsRequired().HasMaxLength(120);
        entity.Property(x => x.Kind).HasConversion<string>().HasMaxLength(24);
        entity.HasIndex(x => new { x.TenantId, x.Name }).IsUnique();
        entity.HasOne(x => x.Tenant).WithMany(x => x.Resources)
            .HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureTenantBusinessHour(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<TenantBusinessHour>();
        entity.ToTable("TenantBusinessHours", table =>
            table.HasCheckConstraint(
                "CK_TenantBusinessHours_Interval",
                "(\"IsClosed\" = TRUE AND \"OpensAt\" IS NULL AND \"ClosesAt\" IS NULL) OR " +
                "(\"IsClosed\" = FALSE AND \"OpensAt\" IS NOT NULL AND \"ClosesAt\" IS NOT NULL AND \"OpensAt\" < \"ClosesAt\")"));
        entity.HasKey(x => x.Id);
        entity.Property(x => x.DayOfWeek).HasConversion<short>();
        entity.HasIndex(x => new { x.TenantId, x.DayOfWeek }).IsUnique();
        entity.HasOne(x => x.Tenant).WithMany(x => x.BusinessHours)
            .HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureEmployeeWorkingHour(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<EmployeeWorkingHour>();
        entity.ToTable("EmployeeWorkingHours", table =>
            table.HasCheckConstraint("CK_EmployeeWorkingHours_Interval", "\"StartsAt\" < \"EndsAt\""));
        entity.HasKey(x => x.Id);
        entity.HasAlternateKey(x => new { x.TenantId, x.Id });
        entity.Property(x => x.DayOfWeek).HasConversion<short>();
        entity.HasIndex(x => new { x.TenantId, x.EmployeeId, x.DayOfWeek }).IsUnique();
        entity.HasOne(x => x.Tenant).WithMany(x => x.EmployeeWorkingHours)
            .HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.Employee).WithMany(x => x.WorkingHours)
            .HasForeignKey(x => new { x.TenantId, x.EmployeeId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureBooking(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Booking>();
        entity.ToTable("Bookings", table =>
        {
            table.HasCheckConstraint("CK_Bookings_Interval", "\"StartsAtUtc\" < \"EndsAtUtc\"");
            table.HasCheckConstraint("CK_Bookings_Price_NonNegative", "\"PriceAtBooking\" >= 0");
        });
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(24);
        entity.Property(x => x.PriceAtBooking).HasPrecision(12, 2);
        entity.HasIndex(x => new { x.TenantId, x.StartsAtUtc });
        entity.HasIndex(x => new { x.TenantId, x.Status, x.StartsAtUtc });
        entity.HasIndex(x => new { x.TenantId, x.CustomerId, x.StartsAtUtc });
        entity.HasIndex(x => new { x.TenantId, x.EmployeeId, x.StartsAtUtc });
        entity.HasIndex(x => new { x.TenantId, x.ResourceId, x.StartsAtUtc });

        entity.HasOne(x => x.Tenant).WithMany(x => x.Bookings)
            .HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.Customer).WithMany(x => x.Bookings)
            .HasForeignKey(x => new { x.TenantId, x.CustomerId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.Service).WithMany(x => x.Bookings)
            .HasForeignKey(x => new { x.TenantId, x.ServiceId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.Employee).WithMany(x => x.Bookings)
            .HasForeignKey(x => new { x.TenantId, x.EmployeeId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.Resource).WithMany(x => x.Bookings)
            .HasForeignKey(x => new { x.TenantId, x.ResourceId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureTenantMembership(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<TenantMembership>();
        entity.ToTable("TenantMemberships");
        entity.HasKey(x => new { x.TenantId, x.UserId });
        entity.Property(x => x.UserId).HasMaxLength(450);
        entity.Property(x => x.Role).HasConversion<string>().HasMaxLength(24);
        entity.HasIndex(x => new { x.UserId, x.TenantId });
        entity.HasOne(x => x.Tenant).WithMany()
            .HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
