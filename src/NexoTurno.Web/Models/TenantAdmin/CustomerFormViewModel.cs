using System.ComponentModel.DataAnnotations;

namespace NexoTurno.Web.Models.TenantAdmin;

public sealed class CustomerFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Escribe el nombre del cliente.")]
    [StringLength(160)]
    [Display(Name = "Nombre")]
    public string DisplayName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Escribe un correo válido.")]
    [StringLength(320)]
    [Display(Name = "Correo electrónico (opcional)")]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "Escribe un teléfono válido.")]
    [StringLength(40)]
    [Display(Name = "Teléfono (opcional)")]
    public string? Phone { get; set; }
}
