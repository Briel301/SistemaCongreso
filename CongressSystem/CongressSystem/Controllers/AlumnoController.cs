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
    public class AlumnoController : Controller
    {
        private readonly CongressSystemContext _DBContext;

        public AlumnoController(CongressSystemContext context)
        {
            _DBContext = context;
        }

        private Persona ObtenerAlumno()
        {
            int idPerson = Convert.ToInt32(User.FindFirst("idPerson")?.Value);
            return _DBContext.Personas.FirstOrDefault(a => a.CodigoPersona == idPerson);
        }

        [HttpGet]
        [Authorize(Roles = "4")]
        public IActionResult AsignacionCurso(int? page)
        {
            var Alumno = ObtenerAlumno();
            if (Alumno == null) return RedirectToAction("Login", "Access");

            var semestresActivos = _DBContext.Pensums
                .Where(s => s.IdCarrera == Alumno.IdCarrera
                         && s.IdJornadaNavigation.EstadoJornada == true
                         && s.IdSemestreNavigation.EstadoSemestre == true)
                .Select(s => new { s.IdSemestre, Nombre = s.IdSemestreNavigation.NombreSemestre })
                .Distinct()
                .ToList();

            ViewBag.Semestres = new SelectList(semestresActivos, "IdSemestre", "Nombre");

            int pageNumber = page ?? 1;
            int pageSize = 10;

            var asignaciones = _DBContext.AsignacionCursos
                .Where(a => a.CodigoPersona == Alumno.CodigoPersona && a.IdCicloNavigation.EstadoCiclo == true)
                .Include(a => a.IdDetallePensumNavigation)
                    .ThenInclude(dp => dp.IdCursoNavigation)
                .Include(a => a.IdDetallePensumNavigation)
                    .ThenInclude(dp => dp.IdPensumNavigation)
                        .ThenInclude(p => p.IdJornadaNavigation)
                .Include(a => a.IdDetallePensumNavigation)
                    .ThenInclude(dp => dp.IdPensumNavigation)
                        .ThenInclude(p => p.IdSemestreNavigation)
                .OrderBy(a => a.IdAsignacion)
                .ToPagedList(pageNumber, pageSize);

            var model = new AsignacionCursoVM.AsignacionVM
            {
                Asignaciones = asignaciones,
                NuevaAsignacion = new AsignacionCursoVM.CrearAsignacion()
            };

            return View(model);
        }

        [HttpGet]
        public JsonResult ObtenerJornadas(int idSemestre)
        {
            var Alumno = ObtenerAlumno();
            if (Alumno == null) return Json(new List<object>());

            var jornadas = _DBContext.Pensums
                .Where(p => p.IdSemestre == idSemestre && p.IdCarrera == Alumno.IdCarrera)
                .Select(p => new { p.IdPensum, NombreJornada = p.IdJornadaNavigation.NombreJornada })
                .Distinct()
                .ToList();

            return Json(jornadas);
        }

        [HttpGet]
        public JsonResult ObtenerCursos(int idPensum)
        {
            var Alumno = ObtenerAlumno();
            if (Alumno == null) return Json(new List<object>());

            var cursosAsignados = _DBContext.AsignacionCursos
                .Where(a => a.CodigoPersona == Alumno.CodigoPersona && a.IdCicloNavigation.EstadoCiclo == true)
                .Select(a => a.IdDetallePensumNavigation.IdCurso)
                .ToList();

            var cursosDisponibles = _DBContext.DetallePensums
                .Where(dp => dp.IdPensum == idPensum && !cursosAsignados.Contains(dp.IdCurso))
                .Select(dp => new { dp.IdDetallePensum, NombreCurso = dp.IdCursoNavigation.NombreCurso })
                .ToList();

            return Json(cursosDisponibles);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AsignacionCurso(AsignacionCursoVM.CrearAsignacion nuevaAsignacion)
        {
            try
            {
                if (!ModelState.IsValid)
                    return RedirectToAction("AsignacionCurso");

                var Alumno = ObtenerAlumno();
                var ciclo = _DBContext.Ciclos.FirstOrDefault(c => c.EstadoCiclo);

                if (Alumno != null && ciclo != null)
                {
                    var asignacion = new AsignacionCurso
                    {
                        CodigoPersona = Alumno.CodigoPersona,
                        IdCiclo = ciclo.IdCiclo,
                        IdDetallePensum = nuevaAsignacion.IdCurso
                    };

                    _DBContext.AsignacionCursos.Add(asignacion);
                    _DBContext.SaveChanges();
                }
                else
                {
                    AlertUtil.SetAlert(this, "¡Atención!", "No se pudo asignar el curso", "warning");
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("AsignacionCurso");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "4")]
        public async Task<IActionResult> EliminarAsignacion(int idAsignacion)
        {
            try
            {
                var oAsignacion = await _DBContext.AsignacionCursos.FirstOrDefaultAsync(a => a.IdAsignacion == idAsignacion);

                if (oAsignacion != null)
                {
                    _DBContext.AsignacionCursos.Remove(oAsignacion);
                    await _DBContext.SaveChangesAsync();

                    AlertUtil.SetAlert(this, "¡Éxito!", "La asignación seleccionada ha sido eliminada.", "success",timer:1500);
                }
                else
                {
                    AlertUtil.SetAlert(this, "¡Aviso!", "La asignación no existe o ya fue eliminada.", "warning");
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("AsignacionCurso");
        }

        [HttpGet]
        [Authorize(Roles = "4")]
        public IActionResult InformacionGeneral()
        {
            return View();
        }
    }
}
