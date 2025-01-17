namespace CryptoApp.Models
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
    }
}
