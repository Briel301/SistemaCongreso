using CongressSystem.Models;
using CongressSystem.Services;
using CongressSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CongressSystem.Controllers
{
    [Authorize(Roles = "1,2,3")]
    public class ReportesController : Controller
    {

        public readonly CongressSystemContext _DBContext;

        public ReportesController(CongressSystemContext context)
        {
            _DBContext = context;
        }
        [HttpGet]
        public IActionResult Reporte(int? facultadId, int? carreraId, int? jornadaId, int? pensumId, int? cursoId)
        {
            // Facultades
            var facultades = _DBContext.Facultads
                .Where(f => f.EstadoFacultad)
                .Select(f => new { f.IdFacultad, f.NombreFacultad })
                .ToList();
            facultades.Insert(0, new { IdFacultad = 0, NombreFacultad = "Seleccione una facultad" });
            ViewBag.Facultades = new SelectList(facultades, "IdFacultad", "NombreFacultad", facultadId ?? 0);

            // Carreras
            var carreras = new List<object> { new { IdCarrera = 0, NombreCarrera = "Seleccione una carrera" } };
            if (facultadId.HasValue)
            {
                carreras.AddRange(_DBContext.Carreras
                    .Where(c => c.IdFacultad == facultadId && c.EstadoCarrera)
                    .Select(c => new { c.IdCarrera, c.NombreCarrera })
                    .ToList());
            }
            ViewBag.Carreras = new SelectList(carreras, "IdCarrera", "NombreCarrera", carreraId ?? 0);

            // Jornadas
            var jornadas = new List<object> { new { IdJornada = 0, NombreJornada = "Seleccione una jornada" } };
            if (carreraId.HasValue)
            {
                jornadas.AddRange(_DBContext.Pensums
                    .Where(p => p.IdCarrera == carreraId && p.IdJornadaNavigation.EstadoJornada)
                    .Select(p => new { p.IdJornada, p.IdJornadaNavigation.NombreJornada })
                    .Distinct()
                    .ToList());
            }
            ViewBag.Jornadas = new SelectList(jornadas, "IdJornada", "NombreJornada", jornadaId ?? 0);

            // Semestres
            var semestres = new List<object> { new { idSemestre = 0, nombreSemestre = "Seleccione un semestre" } };
            if (jornadaId.HasValue)
            {
                semestres.AddRange(_DBContext.Pensums
                    .Where(p => p.IdCarrera == carreraId && p.IdJornada == jornadaId && p.IdSemestreNavigation.EstadoSemestre)
                    .Select(p => new { idSemestre = p.IdPensum, nombreSemestre = p.IdSemestreNavigation.NombreSemestre })
                    .Distinct()
                    .ToList());
            }
            ViewBag.Semestres = new SelectList(semestres, "idSemestre", "nombreSemestre", pensumId ?? 0);

            // Cursos
            var cursos = new List<object> { new { idCurso = 0, nombreCurso = "Seleccione un curso" } };
            if (pensumId.HasValue)
            {
                cursos.AddRange(_DBContext.DetallePensums
                    .Where(d => d.IdPensum == pensumId && d.EstadoDetallePensum)
                    .Select(d => new { idCurso = d.IdDetallePensum, nombreCurso = d.IdCursoNavigation.NombreCurso })
                    .Distinct()
                    .ToList());
            }
            ViewBag.Cursos = new SelectList(cursos, "idCurso", "nombreCurso", cursoId ?? 0);

            // Fechas de exposiciones
            var fechas = new List<DateTime>();
            var alumnos = new List<Persona>();
            string carrera = "";
            string jornada = "";
            string semestre = "";
            string curso = "";

            List<listaAsistencia> asistencias = new List<listaAsistencia>();


            if ((carreraId.HasValue && carreraId != 0) && (cursoId.HasValue && cursoId !=0))
            {
                fechas = _DBContext.ExposicionCarreras
                    .Where(e => e.IdCarrera == carreraId.Value)
                    .Include(e => e.CodigoExposicionNavigation)
                    .AsEnumerable()
                    .Select(e => e.CodigoExposicionNavigation.FechaExposicion.Date)
                    .Distinct()
                    .OrderBy(f => f)
                    .ToList();

                alumnos = _DBContext.Personas
                    .Where(pe => pe.AsignacionCursos
                        .Any(ac => ac.IdDetallePensum == cursoId) &&
                                 pe.Asistencia.Any())
                    .Distinct()
                    .ToList();

                asistencias = _DBContext.Asistencia
                    .Where(asi => asi.CodigoPersonaNavigation.AsignacionCursos
                        .Any(ac => ac.IdDetallePensum == cursoId))
                    .Select(asi => new listaAsistencia
                    {
                        FechaExposicion = asi.CodigoExpoCarreraNavigation
                                              .CodigoExposicionNavigation.FechaExposicion.Date,
                        CodigoPersona = asi.CodigoPersona,
                        EstadoAsistencia = asi.EstadoAsistencia
                    })
                    .Distinct()
                    .ToList();

                var buscarCarrera = _DBContext.Carreras.Find(carreraId);
                carrera = buscarCarrera.NombreCarrera;

                var buscarJornada = _DBContext.Jornada.Find(jornadaId);
                jornada = buscarJornada.NombreJornada;

                var buscarSemestre = _DBContext.Pensums.Include(s => s.IdSemestreNavigation).FirstOrDefault(s => s.IdPensum == pensumId);
                semestre = buscarSemestre.IdSemestreNavigation.NombreSemestre;

                var buscarCurso = _DBContext.DetallePensums.Include(c => c.IdCursoNavigation).FirstOrDefault(c => c.IdDetallePensum == cursoId);
                curso = buscarCurso.IdCursoNavigation.NombreCurso;

            }

            var modelo = new ReporteVM
            {
                FechasExpoCarrera = fechas,
                FacultadId = facultadId,
                CarreraId = carreraId,
                JornadaId = jornadaId,
                PensumId = pensumId,
                CursoId = cursoId,
                Alumnos = alumnos,
                AsistenciaAlumnos = asistencias,
                Carrera = carrera,
                Jornada = jornada,
                Semestre = semestre,
                Curso = curso
                
            };

            return View(modelo);
        }


        [HttpGet]
        public JsonResult GetCarreras(int facultadId)
        {
            var carreras = _DBContext.Carreras
                .Where(c => c.IdFacultad == facultadId && c.EstadoCarrera)
                .Select(c => new { c.IdCarrera, c.NombreCarrera })
                .ToList();
            return Json(carreras);
        }

        [HttpGet]
        public JsonResult GetJornadas(int carreraId)
        {
            var jornadas = _DBContext.Pensums
                .Where(c => c.IdCarrera == carreraId && c.IdJornadaNavigation.EstadoJornada)
                .Select(c => new { c.IdJornada, c.IdJornadaNavigation.NombreJornada })
                .Distinct()
                .ToList();
            return Json(jornadas);
        }

        [HttpGet]
        public JsonResult GetSemestres(int carreraId, int jornadaId)
        {
            var semestres = _DBContext.Pensums
                .Where(c => c.IdCarrera == carreraId && c.IdJornada == jornadaId && c.IdSemestreNavigation.EstadoSemestre)
                .Select(c => new { idSemestre = c.IdPensum, nombreSemestre = c.IdSemestreNavigation.NombreSemestre })
                .Distinct()
                .ToList();
            return Json(semestres);
        }

        [HttpGet]
        public JsonResult ObtenerCursos(int pensumId)
        {
            var cursos = _DBContext.DetallePensums
                .Where(c => c.IdPensum == pensumId && c.EstadoDetallePensum)
                .Select(c => new { idCurso = c.IdDetallePensum, nombreCurso = c.IdCursoNavigation.NombreCurso })
                .Distinct()
                .ToList();
            return Json(cursos);
        }
    }
}
