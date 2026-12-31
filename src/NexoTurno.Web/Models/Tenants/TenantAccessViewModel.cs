namespace NexoTurno.Web.Models.Tenants;

public sealed class TenantAccessViewModel
{
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string BusinessType { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
}
