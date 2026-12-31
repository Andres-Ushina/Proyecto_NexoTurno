using System.ComponentModel.DataAnnotations;
using NexoTurno.Domain.Entities;

namespace NexoTurno.Web.Models.TenantAdmin;

public sealed class BusinessHoursViewModel
{
    public List<BusinessHourRowViewModel> Days { get; set; } = [];
}

public sealed class BusinessHourRowViewModel
{
    public DayOfWeek DayOfWeek { get; set; }

    [Display(Name = "Cerrado")]
    public bool IsClosed { get; set; }

    [Display(Name = "Abre")]
    public TimeOnly? OpensAt { get; set; }

    [Display(Name = "Cierra")]
    public TimeOnly? ClosesAt { get; set; }
}

public sealed class EmployeeHoursViewModel
{
    [Required(ErrorMessage = "Selecciona un empleado.")]
    [Display(Name = "Empleado")]
    public Guid? EmployeeId { get; set; }

    public List<EmployeeHourRowViewModel> Days { get; set; } = [];
}

public sealed class EmployeeHourRowViewModel
{
    public DayOfWeek DayOfWeek { get; set; }
    public bool IsWorking { get; set; }

    [Display(Name = "Empieza")]
    public TimeOnly StartsAt { get; set; } = new(9, 0);

    [Display(Name = "Termina")]
    public TimeOnly EndsAt { get; set; } = new(17, 0);
}
