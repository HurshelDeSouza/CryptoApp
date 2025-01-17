using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace CryptoApp.Models
{
    public class EmailService : IEmailService
    {
        private readonly SmtpSettings _smtpSettings;

        public EmailService(IOptions<SmtpSettings> smtpSettings)
        {
            _smtpSettings = smtpSettings.Value; // Obtiene la configuración SMTP
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(to) || !to.Contains("@"))
            {
                throw new ArgumentException("El destinatario no es válido.");
            }

            using var smtpClient = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
            {
                Credentials = new NetworkCredential(_smtpSettings.Email, _smtpSettings.Password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_smtpSettings.Email),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(to);

            try
            {
                await smtpClient.SendMailAsync(mailMessage);
            }
            catch (SmtpException ex)
            {
                // Manejar errores de autenticación basándose en el mensaje
                if (ex.Message.Contains("Authentication Required"))
                {
                    throw new InvalidOperationException("Credenciales inválidas o autenticación requerida. Verifica tu configuración SMTP.", ex);
                }
                if (ex.Message.Contains("5.7.0"))
                {
                    throw new InvalidOperationException("Problema con la autenticación SMTP. Asegúrate de que las credenciales y configuración sean correctas.", ex);
                }
                throw new InvalidOperationException("Error general al enviar el correo.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Ocurrió un error inesperado al enviar el correo.", ex);
            }
        }
    }
}
