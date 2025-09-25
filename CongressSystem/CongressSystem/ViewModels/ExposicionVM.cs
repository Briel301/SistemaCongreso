using CongressSystem.Models;
using System.ComponentModel.DataAnnotations;
using X.PagedList;

namespace CongressSystem.ViewModels
{
    public class ExposicionVM
    {

        public class AccionExposicion
        {
            public int CodigoExposicion { get; set; }

            [Required(ErrorMessage = "Debe seleccionar un congreso")]
            public int IdCongreso { get; set; }

            [Required(ErrorMessage = "Debe seleccionar un congresista")]
            public int CodigoCongresista { get; set; }

            [Required(ErrorMessage = "El nombre de la exposición es obligatorio")]
            public string NombreExposicion { get; set; } = null!;

            [Required(ErrorMessage = "La fecha de la exposición es obligatoria")]
            public DateOnly FechaExposicion { get; set; }

            [Required(ErrorMessage = "La hora de la exposición es obligatoria")]
            public TimeOnly HoraExposicion { get; set; }

            [Required(ErrorMessage = "El salón de la exposición es obligatorio")]
            public string SalaExposicion { get; set; } = null!;

            public bool EstadoExposicion { get; set; }
        }

        public class ListaVM
        {
            public IPagedList<Exposicion> oExposicion { get; set; }

            public AccionExposicion Accion { get; set; }

        }

    }
}
