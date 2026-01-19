using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppEM.Models;

public partial class Empleado
{
    [Display(Name = "Id Empleado")]
    public int IdEmpleado { get; set; }

    public string? Nombre { get; set; }

    [Display(Name = "Apellido paterno")]
    public string? ApPaterno { get; set; }

    [Display(Name = "Apellido materno")]
    public string? ApMaterno { get; set; }

    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public string? Calle { get; set; }

    [Display(Name = "Código postal")]
    public string? Cp { get; set; }

    public string? Ciudad { get; set; }

    public bool Estatus { get; set; }

    [Display(Name = "Puesto")]
    public int? IdPuesto { get; set; }

    [Display(Name = "Gerente")]
    public int? IdGerente { get; set; }

    public virtual ICollection<Actividade> Actividades { get; set; } = new List<Actividade>();

    public virtual ICollection<HorarioDescanso> HorarioDescansos { get; set; } = new List<HorarioDescanso>();

    public virtual ICollection<Horario> Horarios { get; set; } = new List<Horario>();

    [Display(Name = "Gerente")]
    public virtual Gerente? IdGerenteNavigation { get; set; }

    [Display(Name = "Puesto")]
    public virtual Puesto? IdPuestoNavigation { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
