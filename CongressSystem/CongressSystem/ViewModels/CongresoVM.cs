using CongressSystem.Models;
using X.PagedList;
using System.Collections.Generic;

namespace CongressSystem.ViewModels
{
    public class CongresoVM
    {
        public Congreso oCongreso { get; set; } = null!;
        public IPagedList<Congreso>? ListaCongresos { get; set; }
        public List<Ciclo>? ListaCiclos { get; set; }
    }
}
