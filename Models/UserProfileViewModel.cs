

namespace CryptoApp.Models
{
    public class UserProfileViewModel
    {
        public string ImagenActual { get; set; } = "/images/default-profile.png";
        public string VistaPreviaImagen { get; set; } = "/images/default-preview.png";
        public string NuevaImagen { get; set; } // Imagen seleccionada para actualización
        public string MensajeError { get; set; } // Mensaje de error en el perfil
        public List<PreguntaSeguridad> PreguntasSeguridad { get; set; }
        public List<PreguntaSeguridad> PreguntasDisponibles { get; set; }
        public string NombreUsuario { get; set; } // Nombre del usuario
        public string CorreoElectronico { get; set; } // Correo del usuario

        public UserProfileViewModel()
        {
            PreguntasSeguridad = new List<PreguntaSeguridad>();
            PreguntasDisponibles = new List<PreguntaSeguridad>();
        }
    }

    public class PreguntaSeguridad
    {
        public int Id { get; set; }
        public string Texto { get; set; }
        public bool EsEditable { get; set; } = true; // Valor predeterminado: editable
    }
}
