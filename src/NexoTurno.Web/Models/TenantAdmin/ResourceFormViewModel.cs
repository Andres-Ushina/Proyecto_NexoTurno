using System.ComponentModel.DataAnnotations;
using NexoTurno.Domain.Enums;

namespace NexoTurno.Web.Models.TenantAdmin;

public sealed class ResourceFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Escribe el nombre del recurso.")]
    [StringLength(120)]
    [Display(Name = "Nombre")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 6, ErrorMessage = "Selecciona un tipo de recurso.")]
    [EnumDataType(typeof(ResourceKind), ErrorMessage = "Selecciona un tipo de recurso válido.")]
    [Display(Name = "Tipo")]
    public ResourceKind Kind { get; set; }

    [Range(1, 10000, ErrorMessage = "La capacidad debe ser de al menos una persona.")]
    [Display(Name = "Capacidad")]
    public int Capacity { get; set; } = 1;

    [Display(Name = "Activo")]
    public bool IsActive { get; set; } = true;
}
