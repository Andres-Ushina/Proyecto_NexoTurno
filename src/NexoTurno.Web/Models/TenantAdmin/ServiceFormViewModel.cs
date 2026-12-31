using System.ComponentModel.DataAnnotations;

namespace NexoTurno.Web.Models.TenantAdmin;

public sealed class ServiceFormViewModel
{
    public Guid? Id { get; set; }
    public Guid? CategoryId { get; set; }

    [Required(ErrorMessage = "Escribe el nombre del servicio.")]
    [StringLength(160)]
    [Display(Name = "Nombre")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Descripción (opcional)")]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0", "9999999999.99", ErrorMessage = "El precio debe ser cero o mayor.")]
    [Display(Name = "Precio")]
    public decimal Price { get; set; }

    [Range(1, 1440, ErrorMessage = "La duración debe estar entre 1 y 1440 minutos.")]
    [Display(Name = "Duración en minutos")]
    public int DurationMinutes { get; set; } = 30;

    [Display(Name = "Activo")]
    public bool IsActive { get; set; } = true;
}
