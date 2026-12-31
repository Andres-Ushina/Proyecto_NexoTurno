using System.ComponentModel.DataAnnotations;
using NexoTurno.Domain.Enums;

namespace NexoTurno.Domain.Entities;

public sealed class Tenant
{
    public Guid Id { get; set; }

    [Required, MaxLength(160)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Slug { get; set; } = string.Empty;

    public TenantBusinessType BusinessType { get; set; } = TenantBusinessType.Other;

    [EmailAddress, MaxLength(320)]
    public string? ContactEmail { get; set; }

    [Phone, MaxLength(40)]
    public string? ContactPhone { get; set; }

    [Required, MaxLength(100)]
    public string TimeZoneId { get; set; } = "Etc/UTC";

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    public ICollection<ServiceCategory> ServiceCategories { get; set; } = new List<ServiceCategory>();
    public ICollection<Service> Services { get; set; } = new List<Service>();
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<Resource> Resources { get; set; } = new List<Resource>();
    public ICollection<TenantBusinessHour> BusinessHours { get; set; } = new List<TenantBusinessHour>();
    public ICollection<EmployeeWorkingHour> EmployeeWorkingHours { get; set; } = new List<EmployeeWorkingHour>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
