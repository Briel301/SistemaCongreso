using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class Semestre
{
    public int IdSemestre { get; set; }

    public string NombreSemestre { get; set; } = null!;

    public bool EstadoSemestre { get; set; }

    public virtual ICollection<Pensum> Pensums { get; set; } = new List<Pensum>();
}
