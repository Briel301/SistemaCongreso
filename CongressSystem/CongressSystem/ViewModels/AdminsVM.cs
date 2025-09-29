using System.ComponentModel.DataAnnotations;
using X.PagedList;
using CongressSystem.Models;



namespace CongressSystem.ViewModels
{
    public class AdminsVM
    {

        public class accionAdmin
        {
            public int CodigoAdmin { get; set; }

            [Required(ErrorMessage = "Debe seleccionar un rol")]
            public int IdRol { get; set; }

            [Required(ErrorMessage = "Ingrese sus nombres")]
            [StringLength(50, ErrorMessage = "Los nombres no puede superar los 50 caracteres")]
            public string NombresAdmin { get; set; }

            [Required(ErrorMessage = "Ingrese sus apellidos")]
            [StringLength(50, ErrorMessage = "Los apellidos no puede superar los 50 caracteres")]
            public string ApellidosAdmin { get; set; }

            [Required(ErrorMessage = "Ingrese un correo")]
            [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
            [StringLength(50, ErrorMessage = "El correo no puede superar los 50 caracteres")]
            public string CorreoAdmin { get; set; }
        }

        public class listaVM
        {
            public IPagedList<Persona> oPersonas { get; set; }

            public accionAdmin accion { get; set; }
        }

    }

   
}
