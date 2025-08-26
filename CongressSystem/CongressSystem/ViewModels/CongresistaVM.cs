using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CongressSystem.ViewModels
{
    public class CongresistaVM
    {
        public int CodigoCongresista { get; set; }

        [Required(ErrorMessage = "Se debe seleccionar una abreviatura")]
        public int CodigoAbreviatura { get; set; }

        [Required, StringLength(100)]
        public string NombresCongresista { get; set; } = string.Empty;
        public string? BiografiaCongresista { get; set; }
        public string? FotoCongresista { get; set; }
        public string? ProfesionConferencista { get; set; }
        public bool EstadoCongresista { get; set; }

        public List<SelectListItem>? Abreviaturas { get; set; }

        public string? NombreAbreviatura { get; set; }

    }
}
