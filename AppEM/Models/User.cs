using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppEM.Models;

public partial class User
{
    [Display(Name = "Id Usuario")]
    public int IdUsuario { get; set; }

    public string Usuario { get; set; } = null!;

    [Display(Name = "Contraseña")]
    public string Contrasena { get; set; } = null!;

    public string Rol { get; set; } = null!;

    [Display(Name = "Gerente")]
    public int? IdGerente { get; set; }

    [Display(Name = "Empleado")]
    public int? IdEmpleado { get; set; }

    [Display(Name = "Administrador")]
    public int? IdAdmin { get; set; }

    [Display(Name = "Administrador")]
    public virtual Administrador? IdAdminNavigation { get; set; }

    [Display(Name = "Empleado")]
    public virtual Empleado? IdEmpleadoNavigation { get; set; }

    [Display(Name = "Gerente")]
    public virtual Gerente? IdGerenteNavigation { get; set; }
}
