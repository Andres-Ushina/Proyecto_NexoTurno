using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using NexoTurno.Application.Tenancy;
using NexoTurno.Infrastructure.Persistence;

namespace NexoTurno.Web.Middleware;

public sealed class TenantResolutionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(
        HttpContext context,
        NexoTurnoDbContext dbContext,
        ITenantContextInitializer tenantInitializer)
    {
        var slug = context.Request.RouteValues["tenantSlug"]?.ToString();
        if (string.IsNullOrWhiteSpace(slug))
        {
            await next(context);
            return;
        }

        var tenant = await dbContext.Tenants
            .IgnoreQueryFilters()
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Slug == slug && x.IsActive, context.RequestAborted);

        if (tenant is null)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isPlatformAdmin = context.User.IsInRole("PlatformAdmin");
        tenantInitializer.SetTenant(tenant.Id, tenant.Slug, userId, isPlatformAdmin);

        if (!string.IsNullOrEmpty(userId) && !isPlatformAdmin)
        {
            var membership = await dbContext.TenantMemberships
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.UserId == userId, context.RequestAborted);
            tenantInitializer.SetMembershipRole(membership?.Role);
        }

        await next(context);
    }
}
