using Microsoft.AspNetCore.Mvc;

namespace CongressSystem.Controllers
{
    public class CarreraController : Controller
    {
        public IActionResult Carrera()
        {
            return View("Carrera");
        }
    }
}
