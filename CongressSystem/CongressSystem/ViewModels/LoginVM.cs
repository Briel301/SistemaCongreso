using System.ComponentModel.DataAnnotations;

namespace CongressSystem.ViewModels
{
    public class LoginVM
    {
        [Required (ErrorMessage = "Ingrese un usuario")]
        public required string Usuario { get; set; }

        [Required (ErrorMessage = "Ingrese una contraseña")]
        public required string Password { get; set; }

    }
}
