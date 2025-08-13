using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class Congreso
{
    public int IdCongreso { get; set; }

    public int IdCiclo { get; set; }

    public string TituloCongreso { get; set; } = null!;

    public string SubtituloCongreso { get; set; } = null!;

    public DateTime FechaInicio { get; set; }

    public string DescripcionCongreso { get; set; } = null!;

    public string LugarCongreso { get; set; } = null!;

    public byte[]? LogoCongreso { get; set; }

    public bool EstadoCongreso { get; set; }

    public DateTime FechaFin { get; set; }

    public string DetalleFecha { get; set; } = null!;

    public byte[]? FotoDescripcion { get; set; }

    public virtual ICollection<Exposicion> Exposicions { get; set; } = new List<Exposicion>();

    public virtual Ciclo IdCicloNavigation { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
