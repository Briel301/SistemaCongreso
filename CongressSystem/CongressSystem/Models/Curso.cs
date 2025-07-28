using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class Curso
{
    public int IdCurso { get; set; }

    public string NombreCurso { get; set; } = null!;

    public bool EstadoCurso { get; set; }

    public virtual ICollection<DetallePensum> DetallePensums { get; set; } = new List<DetallePensum>();
}
