using Microsoft.AspNetCore.Mvc;
using CongressSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CongressSystem.Controllers
{
    public class CiclosController : Controller
    {
        private readonly CongressSystemContext _DBContext;


        public CiclosController(CongressSystemContext context)
        {
            _DBContext = context;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            List<Ciclo> Lista = await _DBContext.Ciclos.ToListAsync();
            return View(Lista);
        }

        [HttpGet]
        public IActionResult Nuevo()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Nuevo(Ciclo ciclo)
        {
            await _DBContext.Ciclos.AddAsync(ciclo);
            await _DBContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));  
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Ciclo ciclo = await _DBContext.Ciclos.FirstAsync(e => e.IdCiclo == id);
            return View(ciclo);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Ciclo ciclo)
        {
            _DBContext.Ciclos.Update(ciclo);
            await _DBContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            Ciclo ciclo = await _DBContext.Ciclos.FirstAsync(e => e.IdCiclo == id);

            _DBContext.Ciclos.Remove(ciclo);
            await _DBContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
    }
}