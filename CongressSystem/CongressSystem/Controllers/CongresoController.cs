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
    public class CongresoController : Controller
    {
        private readonly CongressSystemContext _context;

        public CongresoController(CongressSystemContext context)
        {
            _context = context;
        }

        // GET: Congreso
        public async Task<IActionResult> Index()
        {
            var congressSystemContext = _context.Congresos.Include(c => c.IdCicloNavigation);
            return View(await congressSystemContext.ToListAsync());
        }

        // GET: Congreso/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var congreso = await _context.Congresos
                .Include(c => c.IdCicloNavigation)
                .FirstOrDefaultAsync(m => m.IdCongreso == id);
            if (congreso == null)
            {
                return NotFound();
            }

            return View(congreso);
        }

        // GET: Congreso/Create
        public IActionResult Create()
        {
            ViewData["IdCiclo"] = new SelectList(_context.Ciclos, "IdCiclo", "IdCiclo");
            return View();
        }

        // POST: Congreso/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdCongreso,IdCiclo,TituloCongreso,SubtituloCongreso,FechaInicio,DescripcionCongreso,LugarCongreso,LogoCongreso,EstadoCongreso,FechaFin,DetalleFecha,FotoDescripcion")] Congreso congreso)
        {
            ModelState.Remove("IdCicloNavigation");

            if (ModelState.IsValid)
            {
                _context.Add(congreso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdCiclo"] = new SelectList(_context.Ciclos, "IdCiclo", "IdCiclo", congreso.IdCiclo);
            return View(congreso);
        }

        // GET: Congreso/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var congreso = await _context.Congresos.FindAsync(id);
            if (congreso == null)
            {
                return NotFound();
            }
            ViewData["IdCiclo"] = new SelectList(_context.Ciclos, "IdCiclo", "IdCiclo", congreso.IdCiclo);
            return View(congreso);
        }

        // POST: Congreso/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdCongreso,IdCiclo,TituloCongreso,SubtituloCongreso,FechaInicio,DescripcionCongreso,LugarCongreso,LogoCongreso,EstadoCongreso,FechaFin,DetalleFecha,FotoDescripcion")] Congreso congreso)
        {
            if (id != congreso.IdCongreso)
            {
                return NotFound();
            }

            ModelState.Remove("IdCicloNavigation");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(congreso);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Congresos.Any(e => e.IdCongreso == congreso.IdCongreso))     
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
            ViewData["IdCiclo"] = new SelectList(_context.Ciclos, "IdCiclo", "IdCiclo", congreso.IdCiclo);
            return View(congreso);
        }

        // GET: Congreso/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var congreso = await _context.Congresos
                .Include(c => c.IdCicloNavigation)
                .FirstOrDefaultAsync(m => m.IdCongreso == id);
            if (congreso == null)
            {
                return NotFound();
            }

            return View(congreso);
        }

        // POST: Congreso/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var congreso = await _context.Congresos.FindAsync(id);
            if (congreso == null)
                return NotFound();

            try
            {
                _context.Congresos.Remove(congreso);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError(string.Empty, "No se puede borrar porque hay registros dependientes.");
                return View(congreso);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool CongresoExists(int id)
        {
            return _context.Congresos.Any(e => e.IdCongreso == id);
        }
    }
}
