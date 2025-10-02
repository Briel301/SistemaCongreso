using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class Asistencium
{
    public int CodigoAsistencia { get; set; }

    public int CodigoPersona { get; set; }

    public int CodigoExpoCarrera { get; set; }

    public DateTime? FechaAsistencia { get; set; }

    public bool EstadoAsistencia { get; set; }

    public string? Comentario { get; set; }

    public int? Calificacion { get; set; }

    public DateTime? FechaComentario { get; set; }

    public virtual ExposicionCarrera CodigoExpoCarreraNavigation { get; set; } = null!;

    public virtual Persona CodigoPersonaNavigation { get; set; } = null!;
}
