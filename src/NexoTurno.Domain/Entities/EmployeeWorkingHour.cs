namespace NexoTurno.Domain.Entities;

public sealed class EmployeeWorkingHour
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartsAt { get; set; }
    public TimeOnly EndsAt { get; set; }

    public Tenant Tenant { get; set; } = null!;
    public Employee Employee { get; set; } = null!;
}
