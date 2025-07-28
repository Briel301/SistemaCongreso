using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class Ticket
{
    public int CodigoTicket { get; set; }

    public string Ticket1 { get; set; } = null!;

    public DateTime? FechaVenta { get; set; }

    public bool EstadoTicket { get; set; }

    public virtual ICollection<Persona> Personas { get; set; } = new List<Persona>();
}
