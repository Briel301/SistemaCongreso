using System.ComponentModel.DataAnnotations;

namespace CongressSystem.ViewModels
{
    public class RecordVM
    {
        [Required(ErrorMessage = "Ingrese su número de carné")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "El carné debe tener 10 números")]
        public string? CarnePersona { get; set; }

        [Required(ErrorMessage = "Ingrese un correo")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
        [StringLength(50, ErrorMessage = "El correo no puede superar los 50 caracteres")]
        //[RegularExpression(@"^[^@\s]+@udeo\.edu\.gt$", ErrorMessage = "El correo debe terminar en @udeo.edu.gt")]
        public string CorreoPersona { get; set; } = null!;

        [Required(ErrorMessage = "Ingrese sus nombres")]
        [StringLength(50, ErrorMessage = "Los nombres no puede superar los 50 caracteres")]
        public string NombresPersona { get; set; } = null!;

        [Required(ErrorMessage = "Ingrese sus apellidos")]
        [StringLength(50, ErrorMessage = "Los apellidos no puede superar los 50 caracteres")]
        public string ApellidosPersona { get; set; } = null!;

        [Required(ErrorMessage = "Seleccione su facultad")]
        public int? IdFacultad { get; set; }

        [Required(ErrorMessage = "Seleccione su carrera")]
        public int? IdCarrera { get; set; }

        [Required(ErrorMessage = "Seleccione la jornada en la que esté inscrito")]
        public int? IdJornada { get; set; }
    }
}
