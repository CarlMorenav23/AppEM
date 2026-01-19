using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppEM.Models;

public partial class Gerente
{
    [Display(Name = "Id Gerente")]
    public int IdGerente { get; set; }

    public string? Nombre { get; set; }

    [Display(Name = "Apellido paterno")]
    public string? ApPaterno { get; set; }

    [Display(Name = "Apellido materno")]
    public string? ApMaterno { get; set; }

    public string? Departamento { get; set; }

    [Display(Name = "Fecha de contratación")]
    public DateOnly? FechaContratacion { get; set; }

    public virtual ICollection<Actividade> Actividades { get; set; } = new List<Actividade>();

    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
