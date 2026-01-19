using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppEM.Models;

public partial class Horario
{
    [Display(Name = "Id Horario")]
    public int IdHorario { get; set; }

    [Display(Name = "Id Empleado")]
    public int? IdEmpleado { get; set; }

    [Display(Name = "Horario de entrada")]
    public TimeOnly? HoraEntrada { get; set; }

    [Display(Name = "Horario de salida")]
    public TimeOnly? HoraSalida { get; set; }

    [Display(Name = "Id Empleado")]
    public virtual Empleado? IdEmpleadoNavigation { get; set; }
}
