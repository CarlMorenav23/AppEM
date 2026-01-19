using System;
using System.Collections.Generic;

namespace AppEM.Models;

public partial class Puesto
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public decimal? Salario { get; set; }

    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
}
