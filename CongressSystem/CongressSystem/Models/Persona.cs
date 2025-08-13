using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class Persona
{
    public int CodigoPersona { get; set; }

    public int IdRol { get; set; }

    public int CodigoTicket { get; set; }

    public int? IdCarrera { get; set; }

    public string? CarnePersona { get; set; }

    public string NombresPersona { get; set; } = null!;

    public string ApellidosPersona { get; set; } = null!;

    public string UsuarioPersona { get; set; } = null!;

    public string PasswordPersona { get; set; } = null!;

    public string CorreoPersona { get; set; } = null!;

    public bool EstadoPersona { get; set; }

    public int? IdJornada { get; set; }

    public virtual ICollection<AsignacionCurso> AsignacionCursos { get; set; } = new List<AsignacionCurso>();

    public virtual ICollection<Asistencium> Asistencia { get; set; } = new List<Asistencium>();

    public virtual Ticket CodigoTicketNavigation { get; set; } = null!;

    public virtual Carrera? IdCarreraNavigation { get; set; }

    public virtual Jornadum? IdJornadaNavigation { get; set; }

    public virtual Rol IdRolNavigation { get; set; } = null!;
}
