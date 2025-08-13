using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class Ticket
{
    public int CodigoTicket { get; set; }

    public string Ticket1 { get; set; } = null!;

    public DateTime? FechaRegistro { get; set; }

    public bool EstadoTicket { get; set; }

    public int? IdCongreso { get; set; }

    public virtual Congreso? IdCongresoNavigation { get; set; }

    public virtual ICollection<Persona> Personas { get; set; } = new List<Persona>();
}
