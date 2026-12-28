using NexoTurno.Domain.Enums;

namespace NexoTurno.Domain.Entities;

public sealed class TenantMembership
{
    public Guid TenantId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public TenantMembershipRole Role { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public Tenant Tenant { get; set; } = null!;
}
