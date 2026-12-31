using System.ComponentModel.DataAnnotations;

namespace NexoTurno.Domain.Enums;

public enum TenantBusinessType
{
    [Display(Name = "Alojamiento")]
    Hospitality = 1,
    [Display(Name = "Restaurante o cafetería")]
    Restaurant = 2,
    [Display(Name = "Deportes o gimnasio")]
    SportsAndFitness = 3,
    [Display(Name = "Belleza y cuidado personal")]
    BeautyAndPersonalCare = 4,
    [Display(Name = "Salud y atención")]
    Healthcare = 5,
    [Display(Name = "Otro")]
    Other = 6
}
