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

        /*
        [HttpPost]
        public IActionResult Login()
        {
            return View();
        }*/


        [HttpGet]
        public IActionResult Authentication()
        {
            return View();
        }

        //[HttpPost]
        //public IActionResult Authentication ()
        //{
        //    return View();
        //}

        [HttpGet]
        public IActionResult Record()
        {
            return View();
        }

        //[HttpGet]
        //public IActionResult Record()
        //{
        //    return View();
        //}





    }
}
