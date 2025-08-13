using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class Jornadum
{
    public int IdJornada { get; set; }

    public string NombreJornada { get; set; } = null!;

    public bool EstadoJornada { get; set; }

    public virtual ICollection<Pensum> Pensums { get; set; } = new List<Pensum>();

    public virtual ICollection<Persona> Personas { get; set; } = new List<Persona>();
}
