using System.ComponentModel.DataAnnotations;
using NexoTurno.Domain.Enums;

namespace NexoTurno.Domain.Entities;

public sealed class Resource
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    public ResourceKind Kind { get; set; }
    public int Capacity { get; set; } = 1;
    public bool IsActive { get; set; } = true;

    public Tenant Tenant { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
