using NexoTurno.Domain.Enums;

namespace NexoTurno.Domain.Entities;

public sealed class Booking
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ServiceId { get; set; }
    public Guid? EmployeeId { get; set; }
    public Guid? ResourceId { get; set; }

    public DateTimeOffset StartsAtUtc { get; set; }
    public DateTimeOffset EndsAtUtc { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public decimal PriceAtBooking { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public Tenant Tenant { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
    public Service Service { get; set; } = null!;
    public Employee? Employee { get; set; }
    public Resource? Resource { get; set; }
}
