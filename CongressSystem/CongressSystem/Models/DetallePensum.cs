using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class DetallePensum
{
    public int IdDetallePensum { get; set; }

    public int IdCurso { get; set; }

    public int IdPensum { get; set; }

    public bool EstadoDetallePensum { get; set; }

    public virtual ICollection<AsignacionCurso> AsignacionCursos { get; set; } = new List<AsignacionCurso>();

    public virtual Curso IdCursoNavigation { get; set; } = null!;

    public virtual Pensum IdPensumNavigation { get; set; } = null!;
}
