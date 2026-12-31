using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NexoTurno.Infrastructure.Identity;
using NexoTurno.Infrastructure.Persistence;
using NexoTurno.Web.Models.Tenants;

namespace NexoTurno.Web.Controllers;

[Authorize]
public sealed class DashboardController(
    NexoTurnoDbContext dbContext,
    UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Challenge();

        var establishments = await dbContext.TenantMemberships
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.Tenant.IsActive)
            .OrderBy(x => x.Tenant.Name)
            .Select(x => new TenantAccessViewModel
            {
                Name = x.Tenant.Name,
                Slug = x.Tenant.Slug,
                BusinessType = x.Tenant.BusinessType.ToString(),
                Role = x.Role.ToString()
            })
            .ToListAsync(HttpContext.RequestAborted);

        return View(establishments);
    }
}
