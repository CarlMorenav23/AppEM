using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppEM.Models;

public partial class HorarioDescanso
{
    public int Id { get; set; }

    [Display(Name = "Empleado")]
    public int? IdEmpleado { get; set; }

    [Display(Name = "Tiempo de descanso")]
    public string? TiempoDescanso { get; set; }

    public DateTime? Fecha { get; set; }

    [Display(Name = "Empleado")]
    public virtual Empleado? IdEmpleadoNavigation { get; set; }
}
