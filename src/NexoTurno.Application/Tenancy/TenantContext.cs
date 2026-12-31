using NexoTurno.Domain.Enums;

namespace NexoTurno.Application.Tenancy;

public sealed class TenantContext : ITenantContext, ITenantContextInitializer
{
    public Guid? TenantId { get; private set; }
    public string? TenantSlug { get; private set; }
    public string? UserId { get; private set; }
    public bool IsPlatformAdmin { get; private set; }
    public TenantMembershipRole? MembershipRole { get; private set; }

    public void SetTenant(Guid tenantId, string tenantSlug, string? userId, bool isPlatformAdmin)
    {
        TenantId = tenantId;
        TenantSlug = tenantSlug;
        UserId = userId;
        IsPlatformAdmin = isPlatformAdmin;
    }

    public void SetMembershipRole(TenantMembershipRole? membershipRole) => MembershipRole = membershipRole;
}
