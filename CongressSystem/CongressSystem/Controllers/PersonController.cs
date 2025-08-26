using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace CongressSystem.Controllers
{
    [Authorize]
    public class PersonController : Controller
    {
        //pendientes de vista posible separcion de vistas por roles

        [HttpGet]
        public IActionResult Persona()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Rol()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AsignacionCurso()
        {
            return View();
        }
    }
}
