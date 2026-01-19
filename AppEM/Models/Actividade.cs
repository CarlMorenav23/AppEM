using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppEM.Models;

public partial class Actividade
{
    [Display(Name = "Id Actividad")]
    public int IdActivity { get; set; }

    [Display(Name = "Empleado")]
    public int? IdEmpleado { get; set; }

    [Display(Name = "Gerente")]
    public int? IdGerente { get; set; }

    [Display(Name = "Actividad")]
    public string? Descripcion { get; set; }

    [Display(Name = "Evidencia")]
    public string? Evidencia { get; set; }

    [Display(Name = "Fecha Asignada")]
    public DateOnly? FechaAsignada { get; set; }

    [Display(Name = "Fecha Limite")]
    public DateOnly? FechaLimite { get; set; }

    public byte? Estado { get; set; }

    public virtual ICollection<Evaluacion> Evaluacions { get; set; } = new List<Evaluacion>();

    [Display(Name = "Empleado")]
    public virtual Empleado? IdEmpleadoNavigation { get; set; }

    [Display(Name = "Gerente")]
    public virtual Gerente? IdGerenteNavigation { get; set; }
}
