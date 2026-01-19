using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppEM.Models;

public partial class Administrador
{
    [Display(Name = "Id Admin")]
    public int IdAdmin { get; set; }

    public string? Nombre { get; set; }

    public string? Apellidos { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
