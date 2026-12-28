using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using NexoTurno.Application.Identity;
using NexoTurno.Infrastructure.Identity;
using NexoTurno.Web.Models.Account;

namespace NexoTurno.Web.Controllers;

[AutoValidateAntiforgeryToken]
[EnableRateLimiting("account")]
[Route("cuenta")]
public sealed class AccountController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IAccountEmailSender accountEmailSender,
    IConfiguration configuration,
    IWebHostEnvironment environment,
    ILogger<AccountController> logger) : Controller
{
    [HttpGet("registro")]
    [AllowAnonymous]
    public IActionResult Register(string? returnUrl = null) =>
        View(new RegisterViewModel { ReturnUrl = returnUrl });

    [HttpPost("registro")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            DisplayName = model.DisplayName.Trim()
        };

        var result = await userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            AddIdentityErrors(result);
            return View(model);
        }

        await signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToLocal(model.ReturnUrl);
    }

    [HttpGet("iniciar-sesion")]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null) =>
        View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost("iniciar-sesion")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await signInManager.PasswordSignInAsync(
            model.Email.Trim(), model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return RedirectToLocal(model.ReturnUrl);
        }

        ModelState.AddModelError(string.Empty,
            result.IsLockedOut
                ? "La cuenta está bloqueada temporalmente. Inténtalo más tarde."
                : "No se pudo iniciar sesión con esos datos.");
        return View(model);
    }

    [HttpPost("cerrar-sesion")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet("recuperar-contrasena")]
    [AllowAnonymous]
    public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

    [HttpPost("recuperar-contrasena")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await userManager.FindByEmailAsync(model.Email.Trim());
        if (user is not null && !string.IsNullOrWhiteSpace(user.Email))
        {
            try
            {
                var origin = GetTrustedOrigin();
                var resetLink = Url.Action(
                    nameof(ResetPassword), "Account",
                    new { userId = user.Id, code = await userManager.GeneratePasswordResetTokenAsync(user) },
                    origin.Scheme, origin.Authority);

                if (string.IsNullOrWhiteSpace(resetLink))
                {
                    throw new InvalidOperationException("Could not construct the password reset URL.");
                }

                await accountEmailSender.SendPasswordResetLinkAsync(
                    user.Email, resetLink, HttpContext.RequestAborted);
            }
            catch (Exception exception)
            {
                logger.LogError(
                    "Password reset delivery failed ({ExceptionType}). Check the public origin and SMTP settings.",
                    exception.GetType().Name);
            }
        }

        return RedirectToAction(nameof(ForgotPasswordConfirmation));
    }

    [HttpGet("recuperar-contrasena/confirmacion")]
    [AllowAnonymous]
    public IActionResult ForgotPasswordConfirmation() => View();

    [HttpGet("restablecer-contrasena")]
    [AllowAnonymous]
    public IActionResult ResetPassword(string? userId, string? code)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(code))
        {
            return BadRequest("El enlace de recuperación no es válido.");
        }

        return View(new ResetPasswordViewModel { UserId = userId, Code = code });
    }

    [HttpPost("restablecer-contrasena")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await userManager.FindByIdAsync(model.UserId);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "No se pudo validar el enlace de recuperación.");
            return View(model);
        }

        var result = await userManager.ResetPasswordAsync(user, model.Code, model.Password);
        if (result.Succeeded)
        {
            return RedirectToAction(nameof(ResetPasswordConfirmation));
        }

        AddIdentityErrors(result);
        return View(model);
    }

    [HttpGet("restablecer-contrasena/confirmacion")]
    [AllowAnonymous]
    public IActionResult ResetPasswordConfirmation() => View();

    [HttpGet("acceso-denegado")]
    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    private IActionResult RedirectToLocal(string? returnUrl) =>
        Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl!)
            : RedirectToAction("Index", "Dashboard");

    private Uri GetTrustedOrigin()
    {
        var configuredOrigin = configuration["Identity:PublicOrigin"];
        if (Uri.TryCreate(configuredOrigin, UriKind.Absolute, out var origin) &&
            (origin.Scheme == Uri.UriSchemeHttps || (environment.IsDevelopment() && origin.Scheme == Uri.UriSchemeHttp)))
        {
            return origin;
        }

        if (environment.IsDevelopment())
        {
            return new Uri($"{Request.Scheme}://{Request.Host.Value}");
        }

        throw new InvalidOperationException("Identity:PublicOrigin must be configured with the trusted HTTPS origin.");
    }

    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}
