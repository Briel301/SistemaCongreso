using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class Ciclo
{
    public int IdCiclo { get; set; }

    public string NombreCiclo { get; set; } = null!;

    public bool EstadoCiclo { get; set; }

    public virtual ICollection<AsignacionCurso> AsignacionCursos { get; set; } = new List<AsignacionCurso>();

    public virtual ICollection<Congreso> Congresos { get; set; } = new List<Congreso>();
}
