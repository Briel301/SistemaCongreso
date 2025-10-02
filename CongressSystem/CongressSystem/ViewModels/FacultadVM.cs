using CongressSystem.Models;
using System.ComponentModel.DataAnnotations;
using X.PagedList;

namespace CongressSystem.ViewModels
{
    public class FacultadVM
    {
        public class AccionFacultad
        {
            public int IdFacultad { get; set; }

            [Required(ErrorMessage = "Debe ingresar un nombre de facultad")]
            public string NombreFacultad { get; set; } = null!;

            public bool EstadoFacultad { get; set; }
        }

        public class listaVM
        {
            public IPagedList<Facultad> oFacultad { get; set; }

            public AccionFacultad Accion { get; set; }
        }

    }
}
