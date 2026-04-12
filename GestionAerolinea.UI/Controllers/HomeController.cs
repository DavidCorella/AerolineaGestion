using Microsoft.AspNetCore.Mvc;

namespace GestionAerolinea.UI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}