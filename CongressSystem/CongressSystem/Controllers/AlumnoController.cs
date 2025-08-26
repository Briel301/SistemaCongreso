using CongressSystem.Models;
using CongressSystem.Utils;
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
        public IActionResult AsignacionCurso(int? page)
        {
            var Alumno = ObtenerAlumno();
            if (Alumno == null)
            {
                return RedirectToAction("Login", "Access");
            }

            // semestres de la carrera del alumno
            var semestresActivos = _DBContext.Pensums
                .Where(s => s.IdCarrera == Alumno.IdCarrera
                         && s.IdJornadaNavigation.EstadoJornada == true
                         && s.IdSemestreNavigation.EstadoSemestre == true)
                .Select(s => new { s.IdSemestre, Nombre = s.IdSemestreNavigation.NombreSemestre })
                .ToList();

            ViewBag.Semestres = new SelectList(semestresActivos, "IdSemestre", "Nombre");

            int pageNumber = page ?? 1;
            int pageSize = 10;

            // Cursos asignados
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

            return View(asignaciones);
        }

        [HttpGet]
        public JsonResult ObtenerJornadas(int idSemestre)
        {
            var Alumno = ObtenerAlumno();
            if (Alumno == null)
                return Json(new List<object>());

            var jornadas = _DBContext.Pensums
                .Where(p => p.IdSemestre == idSemestre && p.IdCarrera == Alumno.IdCarrera)
                .Select(p => new { p.IdPensum, NombreJornada = p.IdJornadaNavigation.NombreJornada })
                .ToList();

            return Json(jornadas);
        }

        [HttpGet]
        public JsonResult ObtenerCursos(int idPensum)
        {
            var Alumno = ObtenerAlumno();
            if (Alumno == null)
                return Json(new List<object>());

            //cursos ya asignados
            var cursosAsignados = _DBContext.AsignacionCursos
                .Where(a => a.CodigoPersona == Alumno.CodigoPersona && a.IdCicloNavigation.EstadoCiclo == true)
                .Select(a => a.IdDetallePensumNavigation.IdCurso)
                .ToList();

            // cursos disponibles
            var cursosDisponibles = _DBContext.DetallePensums
                .Where(dp => dp.IdPensum == idPensum && !cursosAsignados.Contains(dp.IdCurso))
                .Select(dp => new { dp.IdDetallePensum, NombreCurso = dp.IdCursoNavigation.NombreCurso })
                .ToList();

            return Json(cursosDisponibles);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AsignacionCurso(int idAsignacion)
        {
            try
            {
                var Alumno = ObtenerAlumno();
                var ciclo = _DBContext.Ciclos.FirstOrDefault(c => c.EstadoCiclo == true);

                if (Alumno != null && ciclo != null)
                {
                    AsignacionCurso asignacion = new AsignacionCurso
                    {
                        CodigoPersona = Alumno.CodigoPersona,
                        IdCiclo = ciclo.IdCiclo,
                        IdDetallePensum = idAsignacion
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

            return RedirectToAction("AsignacionCurso", "Alumno");
        }
    }
}
