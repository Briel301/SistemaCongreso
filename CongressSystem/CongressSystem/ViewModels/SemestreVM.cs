using System.ComponentModel.DataAnnotations;
using X.PagedList;
using CongressSystem.Models;

namespace CongressSystem.ViewModels
{
    public class SemestreVM
    {
        public class AccionSemestre
        {
            public int IdSemestre { get; set; }

            [Required(ErrorMessage = "Debe ingresar un nombre de semestre")]
            public string NombreSemestre { get; set; } = null!;

            public bool EstadoSemestre { get; set; }
        }

        public class listaVM
        {
            public IPagedList<Semestre> oSemestre { get; set; }

            public AccionSemestre Accion { get; set; }
        } 
    }
}
