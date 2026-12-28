using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace NexoTurno.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser
{
    [Required, MaxLength(160)]
    public string DisplayName { get; set; } = string.Empty;

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
