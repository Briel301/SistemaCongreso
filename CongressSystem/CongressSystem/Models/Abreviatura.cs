using System;
using System.Collections.Generic;

namespace CongressSystem.Models;

public partial class Abreviatura
{
    public int CodigoAbreviatura { get; set; }

    public string Abreviatura1 { get; set; } = null!;

    public virtual ICollection<Congresistum> Congresista { get; set; } = new List<Congresistum>();
}
