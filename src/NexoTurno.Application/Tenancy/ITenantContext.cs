using NexoTurno.Domain.Enums;

namespace NexoTurno.Application.Tenancy;

public interface ITenantContext
{
    Guid? TenantId { get; }
    string? TenantSlug { get; }
    string? UserId { get; }
    bool IsPlatformAdmin { get; }
    TenantMembershipRole? MembershipRole { get; }
}

public interface ITenantContextInitializer
{
    void SetTenant(Guid tenantId, string tenantSlug, string? userId, bool isPlatformAdmin);
    void SetMembershipRole(TenantMembershipRole? membershipRole);
}
