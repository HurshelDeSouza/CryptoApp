using Microsoft.AspNetCore.Mvc;

namespace CryptoApp.Controllers
{
    public class PrivacyController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
