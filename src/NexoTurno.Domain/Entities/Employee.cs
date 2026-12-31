using System.ComponentModel.DataAnnotations;

namespace NexoTurno.Domain.Entities;

public sealed class Employee
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string? UserId { get; set; }

    [Required, MaxLength(160)]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress, MaxLength(320)]
    public string? Email { get; set; }

    public bool IsActive { get; set; } = true;

    public Tenant Tenant { get; set; } = null!;
    public ICollection<EmployeeService> EmployeeServices { get; set; } = new List<EmployeeService>();
    public ICollection<EmployeeWorkingHour> WorkingHours { get; set; } = new List<EmployeeWorkingHour>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
