using System.ComponentModel.DataAnnotations;

namespace NexoTurno.Domain.Enums;

public enum ResourceKind
{
    [Display(Name = "Habitación")]
    Room = 1,
    [Display(Name = "Mesa")]
    Table = 2,
    [Display(Name = "Cancha")]
    Court = 3,
    [Display(Name = "Consultorio")]
    Office = 4,
    [Display(Name = "Espacio")]
    Space = 5,
    [Display(Name = "Otro")]
    Other = 6
}
