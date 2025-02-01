using CryptoApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace CryptoApp.Controllers
{
    [Authorize]
    public class CryptoController : Controller
    {
        [HttpGet]
        public IActionResult Dashboard()
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "Por favor, inicia sesión para acceder al Dashboard.";
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
        [Authorize]
        [HttpGet]
        public IActionResult UserProfile()
        {
            using (var context = new CryptoDbContext())
            {
                var availableQuestions = context.CustomerQrecoveries.ToList();

                var model = new MultiTabViewModel
                {
                    UserProfile = new UserProfileViewModel
                    {
                        // Inicializa las propiedades necesarias si hay alguna.
                    },
                    SecurityQuestions = new SecurityQuestionsViewModel
                    {
                        AvailableQuestions = availableQuestions // Cargar preguntas de la BD.
                    },
                    ChangePassword = new ChangePasswordViewModel()
                };

                return View(model);
            }
        }

        public IActionResult Activos()
        {
            return View();
        }

        public IActionResult Deposito()
        {
            return View();
        }
        public IActionResult Portafolio()
        {
            return View();
        }

        public IActionResult Resumen()
        {
            return View();
        }

        public IActionResult Retiro
            ()
        {
            return View();
        }

    }
}
