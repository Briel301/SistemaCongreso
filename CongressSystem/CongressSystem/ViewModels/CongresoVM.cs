using CongressSystem.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using X.PagedList;

namespace CongressSystem.ViewModels
{
    public class CongresoVM
    {
        public class AccionCongreso : IValidatableObject
        {
            public int IdCongreso { get; set; }

            [Required(ErrorMessage = "Debe seleccionar un ciclo")]
            public int IdCiclo { get; set; }

            [Required(ErrorMessage = "Debe ingresar un título")]
            public string TituloCongreso { get; set; } = null!;

            [Required(ErrorMessage = "Debe ingresar un subtitulo")]
            public string SubtituloCongreso { get; set; } = null!;

            [Required(ErrorMessage = "Debe ingresar una fecha de inicio")]
            public DateTime FechaInicio { get; set; }

            [Required(ErrorMessage = "Debe ingresar una fecha de fin")]
            public DateTime FechaFin { get; set; }

            [Required(ErrorMessage = "Debe ingresar una descripción")]
            public string DescripcionCongreso { get; set; } = null!;

            [Required(ErrorMessage = "Debe ingresar un lugar")]
            public string LugarCongreso { get; set; } = null!;

            public byte[]? LogoCongreso { get; set; }

            public bool EstadoCongreso { get; set; }

            [Required(ErrorMessage = "Debe ingresar un detalle de la fecha")]
            public string DetalleFecha { get; set; } = null!;

            public byte[]? FotoDescripcion { get; set; }

            public IFormFile? LogoArchivo { get; set; }
            public IFormFile? FotoDescripcionArchivo { get; set; }

            // 🔹 Validación personalizada
            public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
            {
                if (FechaInicio > FechaFin)
                {
                    yield return new ValidationResult(
                        "La fecha de inicio no puede ser mayor que la fecha de fin",
                        new[] { nameof(FechaInicio), nameof(FechaFin) }
                    );
                }
            }
        }

        public class listaVM
        {
            public IPagedList<Congreso> oCongreso { get; set; }
            public AccionCongreso Accion { get; set; }
        }
    }
}
