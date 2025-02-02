namespace CryptoApp.Models
{
    public class SecurityQuestionsViewModel
    {
        public int CustomerId { get; set; }

        // Los ID de las 3 preguntas elegidas
        public int Q1 { get; set; }
        public int Q2 { get; set; }
        public int Q3 { get; set; }

        // Las respuestas que el usuario escribirá
        public string? A1 { get; set; }
        public string? A2 { get; set; }
        public string? A3 { get; set; }
        public string? Token { get; set; }

        // La lista de preguntas disponibles en la BD
        public List<CustomerQrecovery> AvailableQuestions { get; set; } = new List<CustomerQrecovery>();

        public SecurityQuestionsViewModel()
        {
            AvailableQuestions = new List<CustomerQrecovery>();
        }
    }
}