using Microsoft.AspNetCore.Authorization;
using NexoTurno.Domain.Enums;

namespace NexoTurno.Web.Authorization;

public sealed class TenantRoleRequirement(params TenantMembershipRole[] allowedRoles) : IAuthorizationRequirement
{
    public IReadOnlySet<TenantMembershipRole> AllowedRoles { get; } = allowedRoles.ToHashSet();
}
