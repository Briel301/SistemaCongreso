using System.ComponentModel.DataAnnotations;
using X.PagedList;
using CongressSystem.Models;
using static CongressSystem.ViewModels.AsignacionCursoVM;

namespace CongressSystem.ViewModels
{
    public class ListasPersonasVM
    {
        public class editarPersona
        {
            public int CodigoPersona { get; set; }

            [Required(ErrorMessage = "Ingrese sus nombres")]
            [StringLength(50, ErrorMessage = "Los nombres no puede superar los 50 caracteres")]
            public string NombresPersona { get; set; }

            [Required(ErrorMessage = "Ingrese sus apellidos")]
            [StringLength(50, ErrorMessage = "Los apellidos no puede superar los 50 caracteres")]
            public string ApellidosPersona { get; set; }

            [Required(ErrorMessage = "Ingrese un correo")]
            [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
            [StringLength(50, ErrorMessage = "El correo no puede superar los 50 caracteres")]
            //[RegularExpression(@"^[^@\s]+@udeo\.edu\.gt$", ErrorMessage = "El correo debe terminar en @udeo.edu.gt")]
            public string CorreoPersona { get; set; }
        }

        public class listaVM
        {
            public IPagedList<Persona> oPersonas { get; set; }

            public editarPersona edicion { get; set; }
        }

    }
}
