using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CryptoApp.Models
{
    public partial class Customer
    {
        public int IdCustomer { get; set; }
        public int? IdParent { get; set; }
        public sbyte Active { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "El apellido paterno es obligatorio.")]
        public string? ApellidoPaterno { get; set; }
        public string? ApellidoMaterno { get; set; }
        public DateTime? FechaNacimiento { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [Phone(ErrorMessage = "Ingresa un teléfono válido")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
        public string? Email { get; set; }
        public string? PasswdLogin { get; set; }
        public bool? EmailValidated { get; set; }
        public int? ClPais { get; set; }
        public int? IdEstado { get; set; }
        public string? City { get; set; }
        public string? PasswdWithdrawal { get; set; }
        public DateTime? LockedUp { get; set; }
        public int? FailedLoginAttempts { get; set; }
        public bool? AcceptPromoEmail { get; set; } // Aquí se inicializa en el constructor
        public DateTime? Arrival { get; set; }

        public virtual ICollection<CustomerQuestion> CustomerQuestions { get; set; }

        // Constructor para inicializar propiedades predeterminadas
        public Customer()
        {
            CustomerQuestions = new List<CustomerQuestion>(); // Inicializa la colección
            AcceptPromoEmail = false; // Valor predeterminado para el checkbox
        }
    }
}
