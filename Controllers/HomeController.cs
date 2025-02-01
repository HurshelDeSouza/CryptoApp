using System.Diagnostics;
using CryptoApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CryptoApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }


        public IActionResult Privacy()
        {
            return View();
        }

        // Página principal (redirige al login si el usuario no está autenticado)
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetString("UserId");

            // Si no hay sesión activa, redirige al Login
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            // Si hay sesión activa, redirige al Dashboard
            return RedirectToAction("Dashboard", "Crypto");
        }

        // Acción para manejar errores de la aplicación
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            _logger.LogError("An error occurred with RequestId: {RequestId}", Activity.Current?.Id ?? HttpContext.TraceIdentifier);
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
