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
            //informacion de congreso activo
            var congreso = _DBContext.Congresos
                    .Where(c => c.EstadoCongreso == true)
                    .OrderByDescending(c => c.FechaInicio)
                    .FirstOrDefault();


            if (congreso != null)
            {
                HttpContext.Session.SetInt32("IdCongresoActivo", congreso.IdCongreso);
            }

            //lista de congresistas con exposciciones
            var congresistas = _DBContext.Exposicions
             .Include(e => e.CodigoCongresistaNavigation)             
                 .ThenInclude(c => c.CodigoAbreviaturaNavigation)   
             .Where(e => e.EstadoExposicion == true && e.CodigoCongresistaNavigation.EstadoCongresista == true)
             .GroupBy(e => e.CodigoCongresista)
             .Select(g => g.First())
             .ToList();

            //lista de carreras que participan en exposiciones
            var expoCarreras = _DBContext.ExposicionCarreras
                    .Include(e => e.IdCarreraNavigation)
                    .Where(e => e.EstadoExpoCarrera == true)
                    .GroupBy(e => e.IdCarrera)
                    .Select(g => g.First())
                    .ToList()
                    .OrderBy(e =>
                        e.IdCarreraNavigation?.NombreCarrera.Contains("Sistema", StringComparison.OrdinalIgnoreCase) == true ? 1 :
                        e.IdCarreraNavigation?.NombreCarrera.Contains("Civil", StringComparison.OrdinalIgnoreCase) == true ? 2 :
                        e.IdCarreraNavigation?.NombreCarrera.Contains("Industr", StringComparison.OrdinalIgnoreCase) == true ? 3 : 4)
                    .ToList();

            //lista de expociciones activas
            var exposiciones = _DBContext.ExposicionCarreras
                     .Include(e => e.CodigoExposicionNavigation) 
                         .ThenInclude(expo => expo.CodigoCongresistaNavigation)
                         .ThenInclude(c => c.CodigoAbreviaturaNavigation)
                     .Where(e => e.EstadoExpoCarrera == true && e.CodigoExposicionNavigation.EstadoExposicion == true)
                     .OrderBy(e => e.CodigoExposicionNavigation.FechaExposicion)
                     .ToList();



            // Estadísticas dinámicas del congreso
            int totalConferencistas = congresistas.Count;
            int totalCarreras = expoCarreras.Count;

            int totalConferencias = exposiciones
                .Where(e => e.CodigoExposicionNavigation != null)
                .Select(e => e.CodigoExposicion)
                .Distinct()
                .Count();

            if (totalConferencias == 0 && congreso != null)
            {
                totalConferencias = _DBContext.Exposicions
                    .Count(e => e.EstadoExposicion == true && e.IdCongreso == congreso.IdCongreso);
            }

            int totalDias = 1;
            if (congreso != null && congreso.FechaFin >= congreso.FechaInicio)
            {
                totalDias = Math.Max(1, (congreso.FechaFin.Date - congreso.FechaInicio.Date).Days + 1);
            }
            else if (exposiciones.Any(e => e.CodigoExposicionNavigation != null))
            {
                totalDias = Math.Max(1, exposiciones
                    .Where(e => e.CodigoExposicionNavigation != null)
                    .Select(e => e.CodigoExposicionNavigation.FechaExposicion.Date)
                    .Distinct()
                    .Count());
            }

            var modelo = new HomePageVM
            {
                Congreso = congreso,
                Congresistas = congresistas,
                ExposicionCarreras = expoCarreras,
                Exposiciones = exposiciones,
                TotalConferencias = totalConferencias,
                TotalConferencistas = totalConferencistas,
                TotalDias = totalDias,
                TotalCarreras = totalCarreras
            };

            return View(modelo);
        }

        public IActionResult Denied()
        {
            return View();
        }

    }
}
