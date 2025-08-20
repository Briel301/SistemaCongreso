using Microsoft.AspNetCore.Mvc;

namespace CongressSystem.Controllers
{
    public class FacultadController : Controller
    {
        public IActionResult Facultad()
        {
            return View("Facultad");
        }
    }
}
