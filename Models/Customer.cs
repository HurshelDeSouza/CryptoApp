using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CryptoApp.Models
{
    public partial class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCustomer { get; set; }

        public int? IdParent { get; set; }

        [Column(TypeName = "tinyint(1)")]
        public bool Active { get; set; } = true; //Por defecto 1

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength (45)]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "El apellido paterno es obligatorio.")]
        [MaxLength(45)]
        public string? ApellidoPaterno { get; set; }

        [MaxLength(45)]
        public string? ApellidoMaterno { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [Phone(ErrorMessage = "Ingresa un teléfono válido")]
        [MaxLength(45)]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
        [MaxLength(70)]
        public string? Email { get; set; }

        [MaxLength(255)]
        public string? PasswdLogin { get; set; }

        [Column(TypeName = "tinyint(1)")]
        public bool? EmailValidated { get; set; } = false;

        public int? ClPais { get; set; }

        public int? IdEstado { get; set; }

        [MaxLength(45)]
        public string? City { get; set; }

        [MaxLength(45)]
        public string? PasswdWithdrawal { get; set; }

        public DateTime? LockedUp { get; set; }
        public int? FailedLoginAttempts { get; set; } = 0;

        [Column(TypeName = "tinyint(1)")]
        public bool? AcceptPromoEmail { get; set; } = false; // Aquí se inicializa en el constructor

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime? Arrival { get; set; }

        [Column(TypeName = "tinyint(1)")]
        public bool? DocsValidated { get; set; }


        public virtual ICollection<CustomerQuestion> CustomerQuestions { get; set; }

        // Constructor para inicializar propiedades predeterminadas
        public Customer()
        {
            CustomerQuestions = new List<CustomerQuestion>(); // Inicializa la colección
            AcceptPromoEmail = false; // Valor predeterminado para el checkbox
        }
    }
}
