using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class Facultad
{
    public int IdFacultad { get; set; }

    public string NombreFacultad { get; set; } = null!;

    public bool EstadoFacultad { get; set; }

    public virtual ICollection<Carrera> Carreras { get; set; } = new List<Carrera>();
}
