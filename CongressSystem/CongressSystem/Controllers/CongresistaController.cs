using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CongressSystem.Models;
using CongressSystem.ViewModels;

namespace CongressSystem.Controllers
{
    public class CongresistaController : Controller
    {
        private readonly CongressSystemContext _context;

        public CongresistaController(CongressSystemContext context)
        {
            _context = context;
        }

        // GET: Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var entity = await _context.Congresista
                .Include(c => c.CodigoAbreviaturaNavigation)
                .FirstOrDefaultAsync(m => m.CodigoCongresista == id);

            if (entity == null)
            {
                return NotFound();
            }

            var vm = new CongresistaVM
            {
                CodigoCongresista = entity.CodigoCongresista,
                CodigoAbreviatura = entity.CodigoAbreviatura,
                NombresCongresista = entity.NombresCongresista,
                BiografiaCongresista = entity.BiografiaCongresista,
                ProfesionConferencista = entity.ProfesionConferencista,
                EstadoCongresista = entity.EstadoCongresista,
                FotoCongresista = entity.FotoCongresista != null ? "[Imagen cargada]" : "Sin imagen",
                NombreAbreviatura = entity.CodigoAbreviaturaNavigation.Abreviatura1 

            };

            return View(vm);
        }

        // GET: Congresista
        public async Task<IActionResult> Index()
        {
            var lista = await _context.Congresista
                .Include(c => c.CodigoAbreviaturaNavigation)
                .Select(c => new CongresistaVM
                {
                    CodigoCongresista = c.CodigoCongresista,
                    CodigoAbreviatura = c.CodigoAbreviatura,
                    NombresCongresista = c.NombresCongresista,
                    BiografiaCongresista = c.BiografiaCongresista,
                    ProfesionConferencista = c.ProfesionConferencista,
                    EstadoCongresista = c.EstadoCongresista,
                    NombreAbreviatura = c.CodigoAbreviaturaNavigation.Abreviatura1
                })
                .ToListAsync();

            return View(lista);
        }

        // GET: Congresista/Create
        public IActionResult Create()
        {
            var vm = new CongresistaVM
            {
                Abreviaturas = _context.Abreviaturas
                    .Select(a => new SelectListItem
                    {
                        Value = a.CodigoAbreviatura.ToString(),
                        Text = a.Abreviatura1
                    }).ToList()
            };
            return View(vm);
        }

        // POST: Congresista/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CongresistaVM vm)
        {
            if (ModelState.IsValid)
            {
                var entity = new Congresistum
                {
                    CodigoAbreviatura = vm.CodigoAbreviatura,
                    NombresCongresista = vm.NombresCongresista,
                    BiografiaCongresista = vm.BiografiaCongresista ?? "",
                    ProfesionConferencista = vm.ProfesionConferencista ?? "",
                    EstadoCongresista = vm.EstadoCongresista
                };

                _context.Add(entity);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            vm.Abreviaturas = _context.Abreviaturas
                .Select(a => new SelectListItem
                {
                    Value = a.CodigoAbreviatura.ToString(),
                    Text = a.Abreviatura1
                }).ToList();

            return View(vm);
        }

        // GET: Congresista/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var congresista = await _context.Congresista.FindAsync(id);
            if (congresista == null) return NotFound();

            var vm = new CongresistaVM
            {
                CodigoCongresista = congresista.CodigoCongresista,
                CodigoAbreviatura = congresista.CodigoAbreviatura,
                NombresCongresista = congresista.NombresCongresista,
                BiografiaCongresista = congresista.BiografiaCongresista,
                ProfesionConferencista = congresista.ProfesionConferencista,
                EstadoCongresista = congresista.EstadoCongresista,
                Abreviaturas = _context.Abreviaturas
                    .Select(a => new SelectListItem
                    {
                        Value = a.CodigoAbreviatura.ToString(),
                        Text = a.Abreviatura1
                    }).ToList()
            };

            return View(vm);
        }

        // POST: Congresista/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CongresistaVM vm)
        {
            if (id != vm.CodigoCongresista) return NotFound();

            if (!ModelState.IsValid)
            {
                vm.Abreviaturas = _context.Abreviaturas
                    .Select(a => new SelectListItem
                    {
                        Value = a.CodigoAbreviatura.ToString(),
                        Text = a.Abreviatura1
                    }).ToList();

                return View(vm);
            }

            var model = await _context.Congresista.FindAsync(id);
            if (model == null) return NotFound();

            model.CodigoAbreviatura = vm.CodigoAbreviatura;
            model.NombresCongresista = vm.NombresCongresista;
            model.BiografiaCongresista = vm.BiografiaCongresista ?? "";
            model.ProfesionConferencista = vm.ProfesionConferencista ?? "";
            model.EstadoCongresista = vm.EstadoCongresista;

            _context.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Congresista/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var congresista = await _context.Congresista
                .Include(c => c.CodigoAbreviaturaNavigation)
                .FirstOrDefaultAsync(c => c.CodigoCongresista == id);

            if (congresista == null) return NotFound();

            var vm = new CongresistaVM
            {
                CodigoCongresista = congresista.CodigoCongresista,
                CodigoAbreviatura = congresista.CodigoAbreviatura,
                NombresCongresista = congresista.NombresCongresista,
                BiografiaCongresista = congresista.BiografiaCongresista,
                ProfesionConferencista = congresista.ProfesionConferencista,
                EstadoCongresista = congresista.EstadoCongresista,
                NombreAbreviatura = congresista.CodigoAbreviaturaNavigation.Abreviatura1 

            };

            return View(vm);
        }

        // POST: Congresista/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var model = await _context.Congresista.FindAsync(id);
            if (model == null) return NotFound();

            try
            {
                _context.Congresista.Remove(model);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "No se puede borrar porque hay registros dependientes.");
                return View(new CongresistaVM
                {
                    CodigoCongresista = model.CodigoCongresista,
                    NombresCongresista = model.NombresCongresista
                });
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
