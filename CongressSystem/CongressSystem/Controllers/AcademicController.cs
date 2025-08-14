using Microsoft.AspNetCore.Mvc;

namespace CongressSystem.Controllers
{
    public class AcademicController : Controller
    {

        [HttpGet]
        public IActionResult Ciclo()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Facultad()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Carrera()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Curso()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Semestre()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Jornada()
        {
            return View();
        }
    }
}
