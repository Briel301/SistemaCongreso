using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class Carrera
{
    public int IdCarrera { get; set; }

    public int IdFacultad { get; set; }

    public string NombreCarrera { get; set; } = null!;

    public bool EstadoCarrera { get; set; }

    public virtual ICollection<ExposicionCarrera> ExposicionCarreras { get; set; } = new List<ExposicionCarrera>();

    public virtual Facultad IdFacultadNavigation { get; set; } = null!;

    public virtual ICollection<Pensum> Pensums { get; set; } = new List<Pensum>();

    public virtual ICollection<Persona> Personas { get; set; } = new List<Persona>();
}
