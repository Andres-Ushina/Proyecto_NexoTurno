namespace NexoTurno.Domain.Entities;

public sealed class TenantBusinessHour
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly? OpensAt { get; set; }
    public TimeOnly? ClosesAt { get; set; }
    public bool IsClosed { get; set; }

    public Tenant Tenant { get; set; } = null!;
}
