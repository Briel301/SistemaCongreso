using Microsoft.AspNetCore.Mvc;

namespace CongressSystem.Controllers
{
    public class AccessController : Controller
    {

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Atentication()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Registrer()
        {
            return View();
        }





    }
}
