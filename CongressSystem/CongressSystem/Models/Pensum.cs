using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class Pensum
{
    public int IdPensum { get; set; }

    public int IdCarrera { get; set; }

    public int IdSemestre { get; set; }

    public int IdJornada { get; set; }

    public string? NombrePensum { get; set; }

    public bool EstadoPensum { get; set; }

    public virtual ICollection<DetallePensum> DetallePensums { get; set; } = new List<DetallePensum>();

    public virtual Carrera IdCarreraNavigation { get; set; } = null!;

    public virtual Jornadum IdJornadaNavigation { get; set; } = null!;

    public virtual Semestre IdSemestreNavigation { get; set; } = null!;
}
