using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppEM.Models;

public partial class Evaluacion
{
    public int Clave { get; set; }

    [Display(Name = "Fecha de evaluación")]
    public DateOnly? FechaEvaluacion { get; set; }

    public int? Actividad { get; set; }

    [Display(Name = "Calificación")]
    public decimal? Calificacion { get; set; }

    public string? Comentarios { get; set; }

    [Display(Name = "Actividad")]
    public virtual Actividade? ActividadNavigation { get; set; }

    public virtual ICollection<Reporte> Reportes { get; set; } = new List<Reporte>();
}
