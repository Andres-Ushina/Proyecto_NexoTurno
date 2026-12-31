using System.ComponentModel.DataAnnotations;

namespace NexoTurno.Web.Models.TenantAdmin;

public sealed class EmployeeFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Escribe el nombre del empleado.")]
    [StringLength(160)]
    [Display(Name = "Nombre")]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Escribe un correo válido.")]
    [StringLength(320)]
    [Display(Name = "Correo electrónico (opcional)")]
    public string? Email { get; set; }

    [Display(Name = "Activo")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Servicios que puede atender")]
    public List<Guid> ServiceIds { get; set; } = [];
}
