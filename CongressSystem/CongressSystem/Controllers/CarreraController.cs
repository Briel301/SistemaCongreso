using CongressSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;


namespace CongressSystem.Controllers
{
    public class CarreraController : Controller
    {
        private readonly CongressSystemContext _DBContext;

        public CarreraController(CongressSystemContext context)
        {
            _DBContext = context;
        }

        [HttpGet]
        public async Task<IActionResult> Carrera()
        {
            //List<Carrera> Lista = await _DBContext.Carrera.ToListAsync();

            return View("Carrera");
        }
    }
}