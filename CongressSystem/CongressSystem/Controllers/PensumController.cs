using Microsoft.AspNetCore.Mvc;

namespace CongressSystem.Controllers
{
    public class PensumController : Controller
    {

        [HttpGet]
        public IActionResult Pensum()
        {
            return View();
        }

        //falta vista -> posible fusion con pensum
        [HttpGet]
        public IActionResult DetallePensum()
        {
            return View();
        }


    }
}
