using Microsoft.AspNetCore.Mvc;
using CongressSystem.Models;
using CongressSystem.ViewModels;

using Microsoft.EntityFrameworkCore;

namespace CongressSystem.Controllers
{
    public class HomePageController : Controller
    {

        private readonly CongressSystemContext _DBContext;

        public HomePageController(CongressSystemContext context)
        {
            _DBContext = context;
        }


        [HttpGet]
        public IActionResult Index()
        {
            var congreso = _DBContext.Congresos
                    .Where(c => c.EstadoCongreso == true)
                    .OrderByDescending(c => c.FechaInicio)
                    .FirstOrDefault();

            var congresistas = _DBContext.Congresista
                                    .Where(c => c.EstadoCongresista == true)
                                    .ToList();

            var expoCarreras = _DBContext.ExposicionCarreras
                    .Include(e => e.IdCarreraNavigation)
                    .GroupBy(e => e.IdCarrera)
                    .Select(g => g.First())
                    .ToList();

           

            var modelo = new HomePageVM
            {
                Congreso = congreso,
                Congresistas = congresistas,
                ExposicionCarreras = expoCarreras,
                
            };

            return View(modelo);
        }



    }
}
