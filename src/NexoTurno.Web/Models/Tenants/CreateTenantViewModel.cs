using System.ComponentModel.DataAnnotations;
using NexoTurno.Domain.Enums;

namespace NexoTurno.Web.Models.Tenants;

public sealed class CreateTenantViewModel
{
    [Required(ErrorMessage = "Escribe el nombre del establecimiento.")]
    [StringLength(160, ErrorMessage = "El nombre no puede superar los 160 caracteres.")]
    [Display(Name = "Nombre del establecimiento")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 6, ErrorMessage = "Selecciona un tipo de establecimiento.")]
    [EnumDataType(typeof(TenantBusinessType), ErrorMessage = "Selecciona un tipo de establecimiento válido.")]
    [Display(Name = "Tipo de establecimiento")]
    public TenantBusinessType BusinessType { get; set; }

    [EmailAddress(ErrorMessage = "Escribe un correo de contacto válido.")]
    [StringLength(320)]
    [Display(Name = "Correo de contacto (opcional)")]
    public string? ContactEmail { get; set; }

    [Phone(ErrorMessage = "Escribe un teléfono válido.")]
    [StringLength(40)]
    [Display(Name = "Teléfono de contacto (opcional)")]
    public string? ContactPhone { get; set; }

    [Required(ErrorMessage = "Escribe una zona horaria.")]
    [StringLength(100)]
    [Display(Name = "Zona horaria")]
    public string TimeZoneId { get; set; } = "America/Guayaquil";
}
