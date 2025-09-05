using CongressSystem.Models;
using System.ComponentModel.DataAnnotations;
using X.PagedList;

namespace CongressSystem.ViewModels
{
    public class CongresistaVM
    {

        public class AccionCongresista
        {
            public int CodigoCongresista { get; set; }

            [Required(ErrorMessage = "Debe seleccionar una abreviatura")]
            public int CodigoAbreviatura { get; set; }

            [Required(ErrorMessage = "Debe ingresar un nombre de congreso")]
            public string NombresCongresista { get; set; } = null!;

            [Required(ErrorMessage = "Debe ingresar una biografía")]
            public string BiografiaCongresista { get; set; } = null!;

            public byte[]? FotoCongresista { get; set; }

            [Required(ErrorMessage = "Debe ingresar una profesión")]
            public string ProfesionConferencista { get; set; } = null!;

            public bool EstadoCongresista { get; set; }

            public IFormFile? FotoArchivo { get; set; }
        }

        public class listaVM
        {
            public IPagedList<Congresistum> oCongresista { get; set; }
            public AccionCongresista Accion { get; set; }
        }

    }
}
