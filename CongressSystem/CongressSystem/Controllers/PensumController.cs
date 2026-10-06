using CongressSystem.Models;
using CongressSystem.Utils;
using CongressSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace CongressSystem.Controllers
{
    [Authorize]
    public class PensumController : Controller
    {
        private readonly CongressSystemContext _DBContext;

        public PensumController(CongressSystemContext context)
        {
            _DBContext = context;
        }

        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Pensum(int? page, int? opcion, string busqueda, int? idPensum)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Pensums
                .Include(c => c.IdCarreraNavigation)
                .Include(s => s.IdSemestreNavigation)
                .Include(j => j.IdJornadaNavigation)
                .AsQueryable();

            if (User.IsInRole("2"))
                lista = lista.Where(p => p.EstadoPensum).AsQueryable();

            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            PensumVM.AccionPensum ePensum = null;

            if (idPensum.HasValue && idPensum != 0)
            {
                var pensum = _DBContext.Pensums.FirstOrDefault(p => p.IdPensum == idPensum.Value);

                if (pensum != null)
                {
                    ePensum = new PensumVM.AccionPensum
                    {
                        IdPensum = pensum.IdPensum,
                        IdCarrera = pensum.IdCarrera,
                        IdSemestre = pensum.IdSemestre,
                        IdJornada = pensum.IdJornada,
                        NombrePensum = pensum.NombrePensum
                    };
                }
            }

            var model = new PensumVM.listaVM
            {
                oPensum = pagedList,
                Accion = ePensum
            };

            var carrerasActivas = _DBContext.Carreras.Where(c => c.EstadoCarrera).ToList();
            ViewBag.CarrerasList = new SelectList(carrerasActivas, "IdCarrera", "NombreCarrera", ePensum?.IdCarrera);
            
            var jornadasActivas = _DBContext.Jornada.Where(j => j.EstadoJornada).ToList();
            ViewBag.JornadasList = new SelectList(jornadasActivas, "IdJornada", "NombreJornada", ePensum?.IdJornada);
            
            var semestresActivos = _DBContext.Semestres.Where(s => s.EstadoSemestre).ToList();
            ViewBag.SemestresList = new SelectList(semestresActivos, "IdSemestre", "NombreSemestre", ePensum?.IdSemestre);

            // For the custom modal
            ViewBag.Carreras = carrerasActivas;
            ViewBag.Jornadas = jornadasActivas;
            ViewBag.Semestres = semestresActivos;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult AccionPensum(PensumVM.AccionPensum model)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Pensum");
            }

            try
            {
                var pensumEncontrado = _DBContext.Pensums.FirstOrDefault(p => p.IdPensum == model.IdPensum);

                if (pensumEncontrado != null)
                {
                    pensumEncontrado.IdCarrera = model.IdCarrera;
                    pensumEncontrado.IdSemestre = model.IdSemestre;
                    pensumEncontrado.IdJornada = model.IdJornada;
                    pensumEncontrado.NombrePensum = model.NombrePensum;
                    _DBContext.Pensums.Update(pensumEncontrado);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", "Se ha editado el pensum", "success");
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Pensum");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult CambioEstadoPensum(int idPensum)
        {
            try
            {
                var pensumEncontrado = _DBContext.Pensums.FirstOrDefault(p => p.IdPensum == idPensum);
                if (pensumEncontrado != null)
                {
                    pensumEncontrado.EstadoPensum = !pensumEncontrado.EstadoPensum;
                    _DBContext.Pensums.Update(pensumEncontrado);
                    _DBContext.SaveChanges();

                    string mensaje = pensumEncontrado.EstadoPensum
                        ? "El pensum ha sido activado." : "El pensum ha sido desactivado.";
                    AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }
            return RedirectToAction("Pensum");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult EliminarPensum(int idPensum)
        {
            try
            {
                var pensumEncontrado = _DBContext.Pensums.FirstOrDefault(p => p.IdPensum == idPensum);
                if (pensumEncontrado != null)
                {
                    _DBContext.Pensums.Remove(pensumEncontrado);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", $"Se ha eliminado de forma definitiva el pensum de la Base de Datos.", "success", true);
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"No se puede eliminar el pensum porque está relacionado con otros registros.", "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Pensum");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearConfiguracionCompleta(int idCarrera, int idJornada, int idSemestre, string nombreCurso)
        {
            try
            {
                var curso = await _DBContext.Cursos
                    .FirstOrDefaultAsync(c => c.NombreCurso.ToLower() == nombreCurso.ToLower());

                if (curso == null)
                {
                    curso = new Curso { NombreCurso = nombreCurso, EstadoCurso = true };
                    _DBContext.Cursos.Add(curso);
                    await _DBContext.SaveChangesAsync(); 
                }

                var pensum = await _DBContext.Pensums
                    .FirstOrDefaultAsync(p => p.IdCarrera == idCarrera &&
                                             p.IdJornada == idJornada &&
                                             p.IdSemestre == idSemestre);

                if (pensum == null)
                {
                    pensum = new Pensum
                    {
                        IdCarrera = idCarrera,
                        IdJornada = idJornada,
                        IdSemestre = idSemestre,
                        EstadoPensum = true
                    };
                    _DBContext.Pensums.Add(pensum);
                    await _DBContext.SaveChangesAsync();
                }

                var existeDetalle = await _DBContext.DetallePensums
                    .AnyAsync(d => d.IdPensum == pensum.IdPensum && d.IdCurso == curso.IdCurso);

                if (!existeDetalle)
                {
                    var detalle = new DetallePensum
                    {
                        IdPensum = pensum.IdPensum,
                        IdCurso = curso.IdCurso,
                        EstadoDetallePensum = true
                    };
                    _DBContext.DetallePensums.Add(detalle);
                    await _DBContext.SaveChangesAsync();
                }

                AlertUtil.SetAlert(this, "¡Logrado!", "Curso vinculado al pensum exitosamente", "success");
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "Error", "Algo falló: " + ex.Message, "error");
            }

            return RedirectToAction("Pensum"); 
        }
    }
}
