namespace CryptoApp.Models
{
    public class LoginWithSecurityQuestionsViewModel
    {
        public LoginViewModel LoginViewModel { get; set; }
        public SecurityQuestionsViewModel SecurityQuestionsViewModel { get; set; }

        public LoginWithSecurityQuestionsViewModel()
        {
            LoginViewModel = new LoginViewModel();
            SecurityQuestionsViewModel = new SecurityQuestionsViewModel();
        }
    }
}
