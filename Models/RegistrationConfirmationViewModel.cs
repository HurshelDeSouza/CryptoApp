using System.ComponentModel.DataAnnotations;

namespace CryptoApp.Models
{
    public class RegistrationConfirmationViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
           ErrorMessage = "Ingresa un correo válido.")]
        public string? Email { get; set; }
    }
}
