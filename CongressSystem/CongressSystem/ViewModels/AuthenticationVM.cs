using System.ComponentModel.DataAnnotations;

namespace CongressSystem.ViewModels
{
    public class AuthenticationVM
    {
        [Required(ErrorMessage = "Ingrese un número de ticket")]
        [RegularExpression(@"^[A-Z0-9]{6}-[A-Z0-9]{6}$",
            ErrorMessage = "Formato válido: XXXXXX-XXXXXX, solo mayúsculas y números.")]
        public string Ticket { get; set; }

    }
}
