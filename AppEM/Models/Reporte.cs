using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppEM.Models;

public partial class Reporte
{
    public int Folio { get; set; }

    [Display(Name = "Evaluación")]
    public int? Evaluacion { get; set; }

    [Display(Name = "Fecha de generación")]
    public DateOnly? FechaGeneracion { get; set; }

    public byte[]? Archivo { get; set; }

    [Display(Name = "Evaluación")]
    public virtual Evaluacion? EvaluacionNavigation { get; set; }
}
