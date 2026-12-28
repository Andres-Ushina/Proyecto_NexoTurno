namespace NexoTurno.Domain.Entities;

public sealed class EmployeeService
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid ServiceId { get; set; }

    public Tenant Tenant { get; set; } = null!;
    public Employee Employee { get; set; } = null!;
    public Service Service { get; set; } = null!;
}
