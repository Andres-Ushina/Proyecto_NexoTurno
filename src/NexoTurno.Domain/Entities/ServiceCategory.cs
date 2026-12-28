using System.ComponentModel.DataAnnotations;

namespace NexoTurno.Domain.Entities;

public sealed class ServiceCategory
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public Tenant Tenant { get; set; } = null!;
    public ICollection<Service> Services { get; set; } = new List<Service>();
}
