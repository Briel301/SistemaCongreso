using CongressSystem.Models;
using X.PagedList;
using System.Collections.Generic;

namespace CongressSystem.ViewModels
{
    public class ExposicionVM
    {

        public Exposicion oExposicion { get; set; } = new Exposicion();

        public IPagedList<Exposicion> ListaExposiciones { get; set; }

        public List<Congreso> ListaCongresos { get; set; } = new List<Congreso>();
        public List<Congresistum> ListaCongresistas { get; set; } = new List<Congresistum>();
        public List<ExposicionCarrera> ListaCarreras { get; set; } = new List<ExposicionCarrera>();

    }
}
