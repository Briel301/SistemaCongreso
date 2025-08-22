using Microsoft.AspNetCore.Mvc;

namespace CongressSystem.Controllers
{
    public class Tipo_CongresoController : Controller
    {
        public IActionResult Tipo_Congreso()
        {
            return View("Tipo_Congreso");
        }
    }
}
