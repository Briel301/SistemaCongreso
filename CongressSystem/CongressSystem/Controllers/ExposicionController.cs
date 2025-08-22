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
    public class ExposicionController : Controller
    {
        private readonly CongressSystemContext _context;

        public ExposicionController(CongressSystemContext context)
        {
            _context = context;
        }

        // GET: Exposicion
        public async Task<IActionResult> Index()
        {
            var congressSystemContext = _context.Exposicions.Include(e => e.CodigoCongresistaNavigation).Include(e => e.IdCongresoNavigation);
            return View(await congressSystemContext.ToListAsync());
        }

        // GET: Exposicion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exposicion = await _context.Exposicions
                .Include(e => e.CodigoCongresistaNavigation)
                .Include(e => e.IdCongresoNavigation)
                .FirstOrDefaultAsync(m => m.CodigoExposicion == id);
            if (exposicion == null)
            {
                return NotFound();
            }

            return View(exposicion);
        }

        // GET: Exposicion/Create
        public IActionResult Create()
        {
            ViewData["CodigoCongresista"] = new SelectList(_context.Congresista, "CodigoCongresista", "CodigoCongresista");
            ViewData["IdCongreso"] = new SelectList(_context.Congresos, "IdCongreso", "IdCongreso");
            return View();
        }

        // POST: Exposicion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CodigoExposicion,IdCongreso,CodigoCongresista,NombreExposicion,FechaExposicion,SalaExposicion,EstadoExposicion")] Exposicion exposicion)
        {
            ModelState.Remove("CodigoCongresistaNavigation");
            ModelState.Remove("IdCongresoNavigation");

            if (ModelState.IsValid)
            {
                _context.Add(exposicion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CodigoCongresista"] = new SelectList(_context.Congresista, "CodigoCongresista", "CodigoCongresista", exposicion.CodigoCongresista);
            ViewData["IdCongreso"] = new SelectList(_context.Congresos, "IdCongreso", "IdCongreso", exposicion.IdCongreso);
            return View(exposicion);
        }

        // GET: Exposicion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exposicion = await _context.Exposicions.FindAsync(id);
            if (exposicion == null)
            {
                return NotFound();
            }
            ViewData["CodigoCongresista"] = new SelectList(_context.Congresista, "CodigoCongresista", "CodigoCongresista", exposicion.CodigoCongresista);
            ViewData["IdCongreso"] = new SelectList(_context.Congresos, "IdCongreso", "IdCongreso", exposicion.IdCongreso);
            return View(exposicion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CodigoExposicion,IdCongreso,CodigoCongresista,NombreExposicion,FechaExposicion,SalaExposicion,EstadoExposicion")] Exposicion exposicion)
        {
            if (id != exposicion.CodigoExposicion)
            {
                return NotFound();
            }

            ModelState.Remove("CodigoCongresistaNavigation");
            ModelState.Remove("IdCongresoNavigation");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(exposicion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Exposicions.Any(e => e.CodigoExposicion == exposicion.CodigoExposicion))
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
            ViewData["CodigoCongresista"] = new SelectList(_context.Congresista, "CodigoCongresista", "CodigoCongresista", exposicion.CodigoCongresista);
            ViewData["IdCongreso"] = new SelectList(_context.Congresos, "IdCongreso", "IdCongreso", exposicion.IdCongreso);
            return View(exposicion);
        }

        // GET: Exposicion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exposicion = await _context.Exposicions
                .Include(e => e.CodigoCongresistaNavigation)
                .Include(e => e.IdCongresoNavigation)
                .FirstOrDefaultAsync(m => m.CodigoExposicion == id);
            if (exposicion == null)
            {
                return NotFound();
            }

            return View(exposicion);
        }

        // POST: Exposicion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var exposicion = await _context.Exposicions.FindAsync(id);
            if (exposicion == null)
            {
                return NotFound();
            }

            try
            {
                _context.Exposicions.Remove(exposicion);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError(string.Empty, "No se puede borrar porque hay registros dependientes.");
                return View(exposicion);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ExposicionExists(int id)
        {
            return _context.Exposicions.Any(e => e.CodigoExposicion == id);
        }
    }
}
