using Microsoft.AspNetCore.Mvc;

namespace CongressSystem.Controllers
{
    public class ListaCursos_AdminController : Controller
    {
        public IActionResult ListaCursos_Admin()
        {
            return View();
        }
    }
}
