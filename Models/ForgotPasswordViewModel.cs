using System.ComponentModel.DataAnnotations;

namespace CryptoApp.Models
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Formato de correo electrónico inválido.")]
        public string? Email { get; set; }
    }
}
