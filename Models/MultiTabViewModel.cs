namespace CryptoApp.Models
{
    public class MultiTabViewModel
    {
        public UserProfileViewModel UserProfile { get; set; }
        public ChangePasswordViewModel ChangePassword { get; set; }
        public SecurityQuestionsViewModel SecurityQuestions { get; set; } // Si tienes una pestaña de preguntas de seguridad
    }
}
