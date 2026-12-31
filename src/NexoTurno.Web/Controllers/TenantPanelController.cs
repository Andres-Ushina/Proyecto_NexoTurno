using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexoTurno.Application.Tenancy;

namespace NexoTurno.Web.Controllers;

[Authorize(Policy = "TenantMember")]
[Route("establecimientos/{tenantSlug}/panel")]
public sealed class TenantPanelController(ITenantContext tenantContext) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["TenantSlug"] = tenantContext.TenantSlug;
        ViewData["MembershipRole"] = tenantContext.IsPlatformAdmin
            ? "Administrador de plataforma"
            : tenantContext.MembershipRole?.ToString();
        ViewData["CanManage"] = tenantContext.IsPlatformAdmin ||
            tenantContext.MembershipRole is NexoTurno.Domain.Enums.TenantMembershipRole.Owner or
                NexoTurno.Domain.Enums.TenantMembershipRole.Administrator;
        ViewData["AdministrationUrl"] = $"/establecimientos/{Uri.EscapeDataString(tenantContext.TenantSlug ?? string.Empty)}/gestion";
        return View();
    }
}
