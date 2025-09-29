using System.ComponentModel.DataAnnotations;
using X.PagedList;
using CongressSystem.Models;

namespace CongressSystem.ViewModels
{
    public class JornadaVM
    {

        public class AccionJornada()
        {           
            public int IdJornada { get; set; }

            [Required(ErrorMessage = "Debe ingresar un nombre de jornada")]
            public string NombreJornada { get; set; } = null!;

            public bool EstadoJornada { get; set; }
        }

        public class listaVM
        {
            public IPagedList<Jornadum> oJornada { get; set; }

            public AccionJornada Accion { get; set; }
        }


    }
}
