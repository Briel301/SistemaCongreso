using CongressSystem.Models;
using X.PagedList;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CongressSystem.ViewModels
{
    public class CongresoVM
    {
        public Congreso oCongreso { get; set; } = new Congreso();

        [ValidateNever]
        public IPagedList<Congreso> ListaCongresos { get; set; }
        public List<Ciclo> ListaCiclos { get; set; } = new List<Ciclo>();

        //public List<Exposicion> ListaExposiciones { get; set; } = new List<Exposicion>();
    }
}
