using CongressSystem.Models;
using System.ComponentModel.DataAnnotations;
using X.PagedList;

namespace CongressSystem.ViewModels
{
    public class CursoVM
    {
        public class AccionCurso
        {
            public int IdCurso { get; set; }

            [Required(ErrorMessage = "Debe ingresar un nombre de curso")]
            public string NombreCurso { get; set; } = null!;

            public bool EstadoCurso { get; set; }
        }

        public class listaVM
        {
            public IPagedList<Curso> oCurso { get; set; }

            public AccionCurso Accion { get; set; }
        }

    }
}
