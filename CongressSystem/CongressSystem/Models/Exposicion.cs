using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class Exposicion
{
    public int CodigoExposicion { get; set; }

    public int IdCongreso { get; set; }

    public int CodigoCongresista { get; set; }

    public string NombreExposicion { get; set; } = null!;

    public DateTime FechaExposicion { get; set; }

    public string SalaExposicion { get; set; } = null!;

    public bool EstadoExposicion { get; set; }

    public virtual Congresistum CodigoCongresistaNavigation { get; set; } = null!;

    public virtual ICollection<ExposicionCarrera> ExposicionCarreras { get; set; } = new List<ExposicionCarrera>();

    public virtual Congreso IdCongresoNavigation { get; set; } = null!;
}
