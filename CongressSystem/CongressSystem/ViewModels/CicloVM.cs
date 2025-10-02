using CongressSystem.Models;
using System.ComponentModel.DataAnnotations;
using X.PagedList;

namespace CongressSystem.ViewModels
{
    public class CicloVM
    {
        public class AccionCiclo
        {
            public int IdCiclo { get; set; }

            [Required(ErrorMessage = "Debe ingresar un nombre de ciclo")]
            public string NombreCiclo { get; set; } = null!;

            public bool EstadoCiclo { get; set; }
        }

        public class listaVM
        {
            public IPagedList<Ciclo> oCiclo { get; set; }

            public AccionCiclo Accion { get; set; }
        }
    }
}
