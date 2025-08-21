using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CongressSystem.Models;

namespace CongressSystem.Controllers
{
    //[Route("Congresista")]
    public class CongresistaController : Controller
    {
        private readonly CongressSystemContext _context;

        public CongresistaController(CongressSystemContext context)
        {
            _context = context;
        }

        // GET: Congresista
        public async Task<IActionResult> Index()
        {
            var congressSystemContext = _context.Congresista.Include(c => c.CodigoAbreviaturaNavigation);
            return View(await congressSystemContext.ToListAsync());
        }

        // GET: Congresista/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var congresistum = await _context.Congresista
                .Include(c => c.CodigoAbreviaturaNavigation)
                .FirstOrDefaultAsync(m => m.CodigoCongresista == id);
            if (congresistum == null)
            {
                return NotFound();
            }

            return View(congresistum);
        }

        public IActionResult Create()
        {
            ViewData["CodigoAbreviatura"] = new SelectList(_context.Abreviaturas, "CodigoAbreviatura", "CodigoAbreviatura");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CodigoCongresista,CodigoAbreviatura,NombresCongresista,BiografiaCongresista,FotoCongresista,ProfesionConferencista,EstadoCongresista")] Congresistum congresistum)
        {
            // Elimina validación de la navegación
            ModelState.Remove("CodigoAbreviaturaNavigation");

            if (ModelState.IsValid)
            {
                _context.Add(congresistum);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CodigoAbreviatura"] = new SelectList(_context.Abreviaturas, "CodigoAbreviatura", "CodigoAbreviatura", congresistum.CodigoAbreviatura);
            return View(congresistum);
        }

        // GET: Congresista/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var congresistum = await _context.Congresista.FindAsync(id);
            if (congresistum == null)
            {
                return NotFound();
            }

            ViewData["CodigoAbreviatura"] = new SelectList(_context.Abreviaturas, "CodigoAbreviatura", "CodigoAbreviatura", congresistum.CodigoAbreviatura);
            return View(congresistum);
        }

        // POST: Congresista/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CodigoCongresista,CodigoAbreviatura,NombresCongresista,BiografiaCongresista,FotoCongresista,ProfesionConferencista,EstadoCongresista")] Congresistum congresistum)
        {
            if (id != congresistum.CodigoCongresista)
            {
                return NotFound();
            }

            // Evitamos que la navegación sea requerida
            ModelState.Remove("CodigoAbreviaturaNavigation");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(congresistum);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Congresista.Any(e => e.CodigoCongresista == congresistum.CodigoCongresista))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["CodigoAbreviatura"] = new SelectList(_context.Abreviaturas, "CodigoAbreviatura", "CodigoAbreviatura", congresistum.CodigoAbreviatura);
            return View(congresistum);
        }


        // GET: Congresista/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var congresistum = await _context.Congresista
                .Include(c => c.CodigoAbreviaturaNavigation)
                .FirstOrDefaultAsync(m => m.CodigoCongresista == id);
            if (congresistum == null)
            {
                return NotFound();
            }

            return View(congresistum);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var congresistum = await _context.Congresista.FindAsync(id);
            if (congresistum == null)
                return NotFound();

            try
            {
                _context.Congresista.Remove(congresistum);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                // Aquí capturas violaciones de FK
                ModelState.AddModelError(string.Empty, "No se puede borrar porque hay registros dependientes.");
                return View(congresistum);
            }

            return RedirectToAction(nameof(Index));
        }


        private bool CongresistumExists(int id)
        {
            return _context.Congresista.Any(e => e.CodigoCongresista == id);
        }
    }
}
