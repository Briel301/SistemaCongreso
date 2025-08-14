using Microsoft.AspNetCore.Mvc;

namespace CongressSystem.Controllers
{
    public class CongressController : Controller
    {
        [HttpGet]
        public IActionResult Congresista()
        {
            return View();
        }

        //pendiente de vista -> evaluas si es necesario
        [HttpGet]
        public IActionResult Abreviatura()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Congreso()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Conferencia()
        {
            return View();
        }

        //falta vista posible fusion con conferencia
        [HttpGet]
        public IActionResult ConferenciaCarrera()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Ticket()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Asistencia()
        {
            return View();
        }
    }
}
