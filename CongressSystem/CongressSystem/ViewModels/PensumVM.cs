using CongressSystem.Models;
using System.ComponentModel.DataAnnotations;
using X.PagedList;

namespace CongressSystem.ViewModels
{
    public class PensumVM
    {
        public class AccionPensum
        {
            public int IdPensum { get; set; }

            [Required(ErrorMessage = "Debe seleccionar una carrera")]
            [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una carrera")]
            public int IdCarrera { get; set; }

            [Required(ErrorMessage = "Debe seleccionar un semestre")]
            [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un semestre")]
            public int IdSemestre { get; set; }

            [Required(ErrorMessage = "Debe seleccionar una jornada")]
            [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una jornada")]
            public int IdJornada { get; set; }

            public string? NombrePensum { get; set; }

            public bool EstadoPensum { get; set; }
        }

        public class listaVM
        {
            public IPagedList<Pensum> oPensum { get; set; }

            public AccionPensum Accion { get; set; }
        }
    }
}
