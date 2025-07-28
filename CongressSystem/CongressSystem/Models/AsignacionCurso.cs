using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class AsignacionCurso
{
    public int IdAsignacion { get; set; }

    public int CodigoPersona { get; set; }

    public int IdDetallePensum { get; set; }

    public int IdCiclo { get; set; }

    public virtual Persona CodigoPersonaNavigation { get; set; } = null!;

    public virtual Ciclo IdCicloNavigation { get; set; } = null!;

    public virtual DetallePensum IdDetallePensumNavigation { get; set; } = null!;
}
