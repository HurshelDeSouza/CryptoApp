using System;
using System.IO;
using System.Threading.Tasks;

namespace CryptoApp.Services
{
    public class TemplateService
    {
        private readonly string _templatePath;

        public TemplateService()
        {
            // Establecer el path base a la carpeta Templates
            _templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates");
        }

        /// <summary>
        /// Carga el contenido de un archivo HTML desde la carpeta Templates.
        /// </summary>
        /// <param name="templateName">El nombre del archivo (ej: "notificacion_validacion_de_correo.html").</param>
        /// <returns>El contenido del archivo HTML como string.</returns>
        public async Task<string> LoadTemplateAsync(string templateName)
        {
            try
            {
                string filePath = Path.Combine(_templatePath, templateName);

                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"El archivo de template '{templateName}' no se encontró en '{_templatePath}'.");
                }

                return await File.ReadAllTextAsync(filePath);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al cargar el template '{templateName}': {ex.Message}");
            }
        }
    }
}
