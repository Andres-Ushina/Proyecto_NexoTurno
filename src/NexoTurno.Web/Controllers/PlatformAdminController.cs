using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NexoTurno.Web.Controllers;

[Authorize(Policy = "PlatformAdministrator")]
public sealed class PlatformAdminController : Controller
{
    public IActionResult Index() => View();
}
