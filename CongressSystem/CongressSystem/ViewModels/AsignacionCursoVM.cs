using System.ComponentModel.DataAnnotations;
using X.PagedList;
using CongressSystem.Models;

namespace CongressSystem.ViewModels
{
    public class AsignacionCursoVM
    {
        public class CrearAsignacion
        {
            [Required(ErrorMessage = "Seleccione un semestre")]
            public int IdSemestre { get; set; }

            [Required(ErrorMessage = "Seleccione una jornada")]
            public int IdJornada { get; set; }

            [Required(ErrorMessage = "Seleccione un curso")]
            public int IdCurso { get; set; }
        }

        public class AsignacionVM
        {
            public IPagedList<AsignacionCurso> Asignaciones { get; set; }

            public CrearAsignacion NuevaAsignacion { get; set; }
        }
    }
}
