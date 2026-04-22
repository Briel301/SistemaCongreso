using CongressSystem.Models;
using CongressSystem.Utils;
using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;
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
        public IActionResult Pensum(int? page)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Pensums
                .Include(c => c.IdCarreraNavigation)
                .Include(s => s.IdSemestreNavigation)
                .Include(j => j.IdJornadaNavigation)
                .AsQueryable();

            ViewBag.Carreras = _DBContext.Carreras.Where(c => c.EstadoCarrera).ToList();
            ViewBag.Jornadas = _DBContext.Jornada.Where(j => j.EstadoJornada).ToList();
            ViewBag.Semestres = _DBContext.Semestres.ToList();

            var pagedList = lista.ToPagedList(pageNumber, pageSize);
            return View(pagedList);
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
