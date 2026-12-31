using System.ComponentModel.DataAnnotations;

namespace NexoTurno.Web.Models.TenantAdmin;

public sealed class CategoryFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Escribe el nombre de la categoría.")]
    [StringLength(100)]
    [Display(Name = "Nombre")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Activa")]
    public bool IsActive { get; set; } = true;
}
