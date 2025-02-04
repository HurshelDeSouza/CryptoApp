using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CryptoApp.Models
{
    public class UploadDocumentViewModel
    {
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un tipo de documento.")]
        public string DocumentType { get; set; }

        [Required(ErrorMessage = "Debe subir una imagen frontal.")]
        public IFormFile FrontImage { get; set; }

        public IFormFile? BackImage { get; set; } // Opcional, depende del tipo de documento
    }
}
