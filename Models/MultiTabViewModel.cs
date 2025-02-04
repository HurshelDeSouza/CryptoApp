namespace CryptoApp.Models
{
    public class MultiTabViewModel
    {
        public UserProfileViewModel UserProfile { get; set; } = new();
        public ChangePasswordViewModel ChangePassword { get; set; } = new();
        public SecurityQuestionsViewModel SecurityQuestions { get; set; } = new();// Si tienes una pestaña de preguntas de seguridad
        public UpdateSecurityQuestionsViewModel UpdateSecurityQuestions { get; set; } = new();
        public UploadDocumentViewModel UploadDocument { get; set; } = new();

        // Constructor para inicializar las propiedades
        public MultiTabViewModel()
        {
            UserProfile = new UserProfileViewModel();
            ChangePassword = new ChangePasswordViewModel();
            SecurityQuestions = new SecurityQuestionsViewModel();
            UpdateSecurityQuestions = new UpdateSecurityQuestionsViewModel();
            UploadDocument = new UploadDocumentViewModel();
        }
    }
}
