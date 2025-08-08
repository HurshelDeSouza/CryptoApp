using CryptoApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CryptoApp
{
    public static class SeedData
    {
        public static void Initialize(CryptoDbContext context)
        {
            // Asegurar que la base de datos esté creada
            context.Database.EnsureCreated();

            // Verificar si ya hay preguntas de seguridad
            if (context.CustomerQrecoveries.Any())
            {
                return; // Ya hay datos
            }

            // Insertar preguntas de seguridad
            var questions = new CustomerQrecovery[]
            {
                new CustomerQrecovery { Question = "¿Cuál es el nombre de tu primera mascota?" },
                new CustomerQrecovery { Question = "¿En qué ciudad naciste?" },
                new CustomerQrecovery { Question = "¿Cuál es el nombre de tu mejor amigo de la infancia?" },
                new CustomerQrecovery { Question = "¿Cuál es tu comida favorita?" },
                new CustomerQrecovery { Question = "¿Cuál es el nombre de tu escuela primaria?" },
                new CustomerQrecovery { Question = "¿Cuál es tu color favorito?" },
                new CustomerQrecovery { Question = "¿Cuál es el nombre de tu madre?" },
                new CustomerQrecovery { Question = "¿En qué año te graduaste?" }
            };

            context.CustomerQrecoveries.AddRange(questions);

            // Insertar países
            var paises = new Paise[]
            {
                new Paise { Pais = "México", CountryCode = "MX" },
                new Paise { Pais = "Estados Unidos", CountryCode = "US" },
                new Paise { Pais = "España", CountryCode = "ES" },
                new Paise { Pais = "Argentina", CountryCode = "AR" },
                new Paise { Pais = "Colombia", CountryCode = "CO" }
            };

            context.Paises.AddRange(paises);

            // Insertar estados
            var estados = new Estado[]
            {
                new Estado { CountryCode = "MX", Estado1 = "Ciudad de México", IdErp = 1 },
                new Estado { CountryCode = "MX", Estado1 = "Jalisco", IdErp = 2 },
                new Estado { CountryCode = "MX", Estado1 = "Nuevo León", IdErp = 3 },
                new Estado { CountryCode = "MX", Estado1 = "Yucatán", IdErp = 4 },
                new Estado { CountryCode = "MX", Estado1 = "Quintana Roo", IdErp = 5 }
            };

            context.Estados.AddRange(estados);

            context.SaveChanges();
        }
    }
}