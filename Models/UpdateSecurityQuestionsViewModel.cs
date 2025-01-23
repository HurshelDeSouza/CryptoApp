namespace CryptoApp.Models
{
    public class UpdateSecurityQuestionsViewModel
    {
        public int CustomerId { get; set; }

        // IDs de las preguntas seleccionadas
        public int Q1 { get; set; }
        public int Q2 { get; set; }
        public int Q3 { get; set; }

        // Respuestas para las preguntas        
        public string? A1 { get; set; }        
        public string? A2 { get; set; }        
        public string? A3 { get; set; }

        // Preguntas disponibles en la base de datos
        public List<CustomerQrecovery> AvailableQuestions { get; set; }

        public UpdateSecurityQuestionsViewModel()
        {
            AvailableQuestions = new List<CustomerQrecovery>();
        }
    }
}