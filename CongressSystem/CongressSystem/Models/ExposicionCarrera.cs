using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class ExposicionCarrera
{
    public int CodigoExpoCarrera { get; set; }

    public int CodigoExposicion { get; set; }

    public int IdCarrera { get; set; }

    public bool EstadoExpoCarrera { get; set; }

    public virtual ICollection<Asistencium> Asistencia { get; set; } = new List<Asistencium>();

    public virtual Exposicion CodigoExposicionNavigation { get; set; } = null!;

    public virtual Carrera IdCarreraNavigation { get; set; } = null!;
}
