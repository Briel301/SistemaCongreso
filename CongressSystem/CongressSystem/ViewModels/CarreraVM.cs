using CongressSystem.Models;
using System.ComponentModel.DataAnnotations;
using X.PagedList;

namespace CongressSystem.ViewModels
{
    public class CarreraVM
    {
        public class AccionCarrera
        {
            public int IdCarrera { get; set; }

            [Required(ErrorMessage = "Debe ingresar un nombre de carrera")]
            public string NombreCarrera { get; set; } = null!;

            [Required(ErrorMessage = "Debe seleccionar una facultad")]
            [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una facultad")]
            public int IdFacultad { get; set; }

            public bool EstadoCarrera { get; set; }
        }

        public class listaVM
        {
            public IPagedList<Carrera> oCarrera { get; set; }

            public AccionCarrera Accion { get; set; }
        }
    }
}
