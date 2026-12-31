using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using NexoTurno.Application.Tenancy;

namespace NexoTurno.Web.Authorization;

public sealed class TenantRoleAuthorizationHandler(ITenantContext tenantContext)
    : AuthorizationHandler<TenantRoleRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        TenantRoleRequirement requirement)
    {
        var authenticatedUserId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (tenantContext.IsPlatformAdmin ||
            (tenantContext.TenantId.HasValue &&
             !string.IsNullOrEmpty(authenticatedUserId) &&
             tenantContext.UserId == authenticatedUserId &&
             tenantContext.MembershipRole is { } role && requirement.AllowedRoles.Contains(role)))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
