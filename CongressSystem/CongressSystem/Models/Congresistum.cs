using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongressSystem.Models;

public partial class Congresistum
{
    public int CodigoCongresista { get; set; }

    public int CodigoAbreviatura { get; set; }

    public string NombresCongresista { get; set; } = null!;

    public string BiografiaCongresista { get; set; } = null!;

    public byte[]? FotoCongresista { get; set; }

    public string ProfesionConferencista { get; set; } = null!;

    public bool EstadoCongresista { get; set; }

    public virtual Abreviatura CodigoAbreviaturaNavigation { get; set; } = null!;

    public virtual ICollection<Exposicion> Exposicions { get; set; } = new List<Exposicion>();
}
