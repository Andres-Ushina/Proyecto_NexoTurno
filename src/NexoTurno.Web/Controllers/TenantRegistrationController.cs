using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexoTurno.Domain.Entities;
using NexoTurno.Domain.Enums;
using NexoTurno.Infrastructure.Identity;
using NexoTurno.Infrastructure.Persistence;
using NexoTurno.Web.Models.Tenants;

namespace NexoTurno.Web.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
[Route("establecimientos")]
public sealed class TenantRegistrationController(
    NexoTurnoDbContext dbContext,
    UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet("registrar")]
    public IActionResult Create() => View(new CreateTenantViewModel());

    [HttpPost("registrar")]
    public async Task<IActionResult> Create(CreateTenantViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            _ = TimeZoneInfo.FindSystemTimeZoneById(model.TimeZoneId.Trim());
        }
        catch (Exception exception) when (exception is TimeZoneNotFoundException or InvalidTimeZoneException or ArgumentException)
        {
            ModelState.AddModelError(nameof(model.TimeZoneId), "Selecciona una zona horaria reconocida.");
            return View(model);
        }

        var owner = await userManager.GetUserAsync(User);
        if (owner is null)
        {
            return Challenge();
        }

        var slug = await CreateAvailableSlugAsync(model.Name, HttpContext.RequestAborted);
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = model.Name.Trim(),
            Slug = slug,
            BusinessType = model.BusinessType,
            ContactEmail = NormalizeOptional(model.ContactEmail),
            ContactPhone = NormalizeOptional(model.ContactPhone),
            TimeZoneId = model.TimeZoneId.Trim(),
            IsActive = true
        };

        dbContext.Tenants.Add(tenant);
        dbContext.TenantMemberships.Add(new TenantMembership
        {
            TenantId = tenant.Id,
            UserId = owner.Id,
            Role = TenantMembershipRole.Owner
        });

        try
        {
            await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        }
        catch (DbUpdateException exception) when (IsTenantSlugConflict(exception))
        {
            ModelState.AddModelError(string.Empty,
                "Otro establecimiento acaba de usar una dirección similar. Inténtalo de nuevo.");
            return View(model);
        }

        return Redirect($"/establecimientos/{Uri.EscapeDataString(tenant.Slug)}/panel");
    }

    private async Task<string> CreateAvailableSlugAsync(string name, CancellationToken cancellationToken)
    {
        var baseSlug = Slugify(name);
        if (string.IsNullOrWhiteSpace(baseSlug))
        {
            baseSlug = $"establecimiento-{Guid.NewGuid():N}"[..30];
        }

        baseSlug = baseSlug[..Math.Min(baseSlug.Length, 80)];
        var candidate = baseSlug;
        var suffix = 2;

        while (await dbContext.Tenants.IgnoreQueryFilters().AnyAsync(x => x.Slug == candidate, cancellationToken))
        {
            var suffixText = $"-{suffix++}";
            candidate = $"{baseSlug[..Math.Min(baseSlug.Length, 80 - suffixText.Length)]}{suffixText}";
        }

        return candidate;
    }

    private static string Slugify(string value)
    {
        var normalized = value.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);
        var separatorPending = false;

        foreach (var character in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsAsciiLetterOrDigit(character))
            {
                if (separatorPending && builder.Length > 0)
                {
                    builder.Append('-');
                }

                builder.Append(character);
                separatorPending = false;
            }
            else
            {
                separatorPending = true;
            }
        }

        return builder.ToString();
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static bool IsTenantSlugConflict(DbUpdateException exception) =>
        exception.InnerException is Npgsql.PostgresException
        {
            SqlState: Npgsql.PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_Tenants_Slug"
        };
}
