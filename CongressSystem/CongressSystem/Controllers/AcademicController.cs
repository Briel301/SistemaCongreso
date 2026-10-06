using CongressSystem.Models;
using CongressSystem.Services;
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
    public class AcademicController : Controller
    {

        private readonly CongressSystemContext _DBContext;

        public AcademicController(CongressSystemContext context)
        {
            _DBContext = context;
        }

        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Ciclo(int? page, int? opcion, string busqueda, int? idCiclo)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Ciclos.AsQueryable();

            if (User.IsInRole("2"))
                lista = lista.Where(c => c.EstadoCiclo).AsQueryable();

            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            CicloVM.AccionCiclo eCiclo = null;

            if (idCiclo.HasValue)
            {
                if (idCiclo != 0)
                {
                    var ciclo = _DBContext.Ciclos.FirstOrDefault(c => c.IdCiclo == idCiclo.Value);

                    if (ciclo != null)
                    {
                        eCiclo = new CicloVM.AccionCiclo
                        {
                            IdCiclo = ciclo.IdCiclo,
                            NombreCiclo = ciclo.NombreCiclo,
                        };
                    }
                }
                else
                {
                    eCiclo = new CicloVM.AccionCiclo();
                }
            }

            var model = new CicloVM.listaVM
            {
                oCiclo = pagedList,
                Accion = eCiclo
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult AccionCiclo(CicloVM.AccionCiclo model)
        {
            if (!ModelState.IsValid)
            {
                var lista = _DBContext.Ciclos.AsQueryable();

                if (User.IsInRole("2"))
                {
                    lista = lista.Where(c => c.EstadoCiclo).AsQueryable();
                }

                var pagedList = lista.ToPagedList(1, 10);

                var vm = new CicloVM.listaVM
                {
                    oCiclo = pagedList,
                    Accion = model
                };
                return View("Ciclo", vm);
            }

            if (model.IdCiclo == 0) // Guardar
            {
                try
                {
                    var nuevoCiclo = new Ciclo
                    {
                        NombreCiclo = model.NombreCiclo,
                        EstadoCiclo = true
                    };

                    _DBContext.Ciclos.Add(nuevoCiclo);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", "Se ha creado un nuevo ciclo", "success");
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }
            }
            else // Editar
            {
                try
                {
                    var cicloEncontrado = _DBContext.Ciclos.FirstOrDefault(c => c.IdCiclo == model.IdCiclo);

                    if (cicloEncontrado != null)
                    {
                        cicloEncontrado.NombreCiclo = model.NombreCiclo;
                        _DBContext.Ciclos.Update(cicloEncontrado);
                        _DBContext.SaveChanges();

                        AlertUtil.SetAlert(this, "¡Éxito!", "Se ha editado el ciclo", "success");
                    }
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }
            }

            return RedirectToAction("Ciclo");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult CambioEstadoCiclo(int idCiclo)
        {
            try
            {
                var cicloEncontrado = _DBContext.Ciclos.FirstOrDefault(c => c.IdCiclo == idCiclo);
                if (cicloEncontrado != null)
                {
                    cicloEncontrado.EstadoCiclo = !cicloEncontrado.EstadoCiclo;
                    _DBContext.Ciclos.Update(cicloEncontrado);
                    _DBContext.SaveChanges();

                    string mensaje = cicloEncontrado.EstadoCiclo
                        ? "El ciclo ha sido activado." : "El ciclo ha sido desactivado.";
                    AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }
            return RedirectToAction("Ciclo");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult EliminarCiclo(int idCiclo)
        {
            try
            {
                var cicloEncontrado = _DBContext.Ciclos.FirstOrDefault(c => c.IdCiclo == idCiclo);
                if (cicloEncontrado != null)
                {
                    _DBContext.Ciclos.Remove(cicloEncontrado);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", $"Se ha eliminado de forma definitiva el ciclo de la Base de Datos.", "success", true);
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"No se puede eliminar el ciclo porque está relacionado con otros registros.", "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Ciclo");
        }


        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Facultad(int? page, int? opcion, string busqueda, int? idFacultad)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Facultads.AsQueryable();

            if (User.IsInRole("2"))
                lista = lista.Where(f => f.EstadoFacultad).AsQueryable();

            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            FacultadVM.AccionFacultad eFacultad = null;

            if (idFacultad.HasValue)
            {
                if (idFacultad != 0)
                {
                    var facultad = _DBContext.Facultads.FirstOrDefault(f => f.IdFacultad == idFacultad.Value);

                    if (facultad != null)
                    {
                        eFacultad = new FacultadVM.AccionFacultad
                        {
                            IdFacultad = facultad.IdFacultad,
                            NombreFacultad = facultad.NombreFacultad,
                        };
                    }
                }
                else
                {
                    eFacultad = new FacultadVM.AccionFacultad();
                }
            }

            var model = new FacultadVM.listaVM
            {
                oFacultad = pagedList,
                Accion = eFacultad
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult AccionFacultad(FacultadVM.AccionFacultad model)
        {
            if (!ModelState.IsValid)
            {
                var lista = _DBContext.Facultads.AsQueryable();

                if (User.IsInRole("2"))
                {
                    lista = lista.Where(f => f.EstadoFacultad).AsQueryable();
                }

                var pagedList = lista.ToPagedList(1, 10);

                var vm = new FacultadVM.listaVM
                {
                    oFacultad = pagedList,
                    Accion = model
                };
                return View("Facultad", vm);
            }

            if (model.IdFacultad == 0) // Guardar
            {
                try
                {
                    var nuevaFacultad = new Facultad
                    {
                        NombreFacultad = model.NombreFacultad,
                        EstadoFacultad = true
                    };

                    _DBContext.Facultads.Add(nuevaFacultad);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", "Se ha creado una nueva facultad", "success");
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }
            }
            else // Editar
            {
                try
                {
                    var facultadEncontrada = _DBContext.Facultads.FirstOrDefault(f => f.IdFacultad == model.IdFacultad);

                    if (facultadEncontrada != null)
                    {
                        facultadEncontrada.NombreFacultad = model.NombreFacultad;
                        _DBContext.Facultads.Update(facultadEncontrada);
                        _DBContext.SaveChanges();

                        AlertUtil.SetAlert(this, "¡Éxito!", "Se ha editado la facultad", "success");
                    }
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }
            }

            return RedirectToAction("Facultad");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult CambioEstadoFacultad(int idFacultad)
        {
            try
            {
                var facultadEncontrada = _DBContext.Facultads.FirstOrDefault(f => f.IdFacultad == idFacultad);
                if (facultadEncontrada != null)
                {
                    facultadEncontrada.EstadoFacultad = !facultadEncontrada.EstadoFacultad;
                    _DBContext.Facultads.Update(facultadEncontrada);
                    _DBContext.SaveChanges();

                    string mensaje = facultadEncontrada.EstadoFacultad
                        ? "La facultad ha sido activada." : "La facultad ha sido desactivada.";
                    AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }
            return RedirectToAction("Facultad");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult EliminarFacultad(int idFacultad)
        {
            try
            {
                var facultadEncontrada = _DBContext.Facultads.FirstOrDefault(f => f.IdFacultad == idFacultad);
                if (facultadEncontrada != null)
                {
                    _DBContext.Facultads.Remove(facultadEncontrada);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", $"Se ha eliminado de forma definitiva la facultad de la Base de Datos.", "success", true);
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"No se puede eliminar la facultad porque está relacionada con otros registros.", "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Facultad");
        }


        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Carrera(int? page, int? opcion, string busqueda, int? idCarrera)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Carreras.Include(c => c.IdFacultadNavigation).AsQueryable();

            if (User.IsInRole("2"))
                lista = lista.Where(c => c.EstadoCarrera).AsQueryable();

            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            CarreraVM.AccionCarrera eCarrera = null;

            if (idCarrera.HasValue)
            {
                if (idCarrera != 0)
                {
                    var carrera = _DBContext.Carreras.FirstOrDefault(c => c.IdCarrera == idCarrera.Value);

                    if (carrera != null)
                    {
                        eCarrera = new CarreraVM.AccionCarrera
                        {
                            IdCarrera = carrera.IdCarrera,
                            NombreCarrera = carrera.NombreCarrera,
                            IdFacultad = carrera.IdFacultad
                        };
                    }
                }
                else
                {
                    eCarrera = new CarreraVM.AccionCarrera();
                }
            }

            var model = new CarreraVM.listaVM
            {
                oCarrera = pagedList,
                Accion = eCarrera
            };

            var facultadesActivas = _DBContext.Facultads.Where(f => f.EstadoFacultad).ToList();
            ViewBag.Facultades = new SelectList(facultadesActivas, "IdFacultad", "NombreFacultad", eCarrera?.IdFacultad);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult AccionCarrera(CarreraVM.AccionCarrera model)
        {
            if (!ModelState.IsValid)
            {
                var lista = _DBContext.Carreras.Include(c => c.IdFacultadNavigation).AsQueryable();

                if (User.IsInRole("2"))
                {
                    lista = lista.Where(c => c.EstadoCarrera).AsQueryable();
                }

                var pagedList = lista.ToPagedList(1, 10);

                var vm = new CarreraVM.listaVM
                {
                    oCarrera = pagedList,
                    Accion = model
                };
                
                var facultadesActivas = _DBContext.Facultads.Where(f => f.EstadoFacultad).ToList();
                ViewBag.Facultades = new SelectList(facultadesActivas, "IdFacultad", "NombreFacultad", model.IdFacultad);

                return View("Carrera", vm);
            }

            if (model.IdCarrera == 0) // Guardar
            {
                try
                {
                    var nuevaCarrera = new Carrera
                    {
                        NombreCarrera = model.NombreCarrera,
                        IdFacultad = model.IdFacultad,
                        EstadoCarrera = true
                    };

                    _DBContext.Carreras.Add(nuevaCarrera);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", "Se ha creado una nueva carrera", "success");
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }
            }
            else // Editar
            {
                try
                {
                    var carreraEncontrada = _DBContext.Carreras.FirstOrDefault(c => c.IdCarrera == model.IdCarrera);

                    if (carreraEncontrada != null)
                    {
                        carreraEncontrada.NombreCarrera = model.NombreCarrera;
                        carreraEncontrada.IdFacultad = model.IdFacultad;
                        _DBContext.Carreras.Update(carreraEncontrada);
                        _DBContext.SaveChanges();

                        AlertUtil.SetAlert(this, "¡Éxito!", "Se ha editado la carrera", "success");
                    }
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }
            }

            return RedirectToAction("Carrera");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult CambioEstadoCarrera(int idCarrera)
        {
            try
            {
                var carreraEncontrada = _DBContext.Carreras.FirstOrDefault(c => c.IdCarrera == idCarrera);
                if (carreraEncontrada != null)
                {
                    carreraEncontrada.EstadoCarrera = !carreraEncontrada.EstadoCarrera;
                    _DBContext.Carreras.Update(carreraEncontrada);
                    _DBContext.SaveChanges();

                    string mensaje = carreraEncontrada.EstadoCarrera
                        ? "La carrera ha sido activada." : "La carrera ha sido desactivada.";
                    AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }
            return RedirectToAction("Carrera");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult EliminarCarrera(int idCarrera)
        {
            try
            {
                var carreraEncontrada = _DBContext.Carreras.FirstOrDefault(c => c.IdCarrera == idCarrera);
                if (carreraEncontrada != null)
                {
                    _DBContext.Carreras.Remove(carreraEncontrada);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", $"Se ha eliminado de forma definitiva la carrera de la Base de Datos.", "success", true);
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"No se puede eliminar la carrera porque está relacionada con otros registros.", "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Carrera");
        }

        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Curso(int? page, int? opcion, string busqueda, int? idCurso)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Cursos.AsQueryable();

            if (User.IsInRole("2"))
                lista = lista.Where(c => c.EstadoCurso).AsQueryable();

            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            CursoVM.AccionCurso eCurso = null;

            if (idCurso.HasValue)
            {
                if (idCurso != 0)
                {
                    var curso = _DBContext.Cursos.FirstOrDefault(c => c.IdCurso == idCurso.Value);

                    if (curso != null)
                    {
                        eCurso = new CursoVM.AccionCurso
                        {
                            IdCurso = curso.IdCurso,
                            NombreCurso = curso.NombreCurso,
                        };
                    }
                }
                else
                {
                    eCurso = new CursoVM.AccionCurso();
                }
            }

            var model = new CursoVM.listaVM
            {
                oCurso = pagedList,
                Accion = eCurso
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult AccionCurso(CursoVM.AccionCurso model)
        {
            if (!ModelState.IsValid)
            {
                var lista = _DBContext.Cursos.AsQueryable();

                if (User.IsInRole("2"))
                {
                    lista = lista.Where(c => c.EstadoCurso).AsQueryable();
                }

                var pagedList = lista.ToPagedList(1, 10);

                var vm = new CursoVM.listaVM
                {
                    oCurso = pagedList,
                    Accion = model
                };
                return View("Curso", vm);
            }

            if (model.IdCurso == 0) // Guardar
            {
                try
                {
                    var nuevoCurso = new Curso
                    {
                        NombreCurso = model.NombreCurso,
                        EstadoCurso = true
                    };

                    _DBContext.Cursos.Add(nuevoCurso);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", "Se ha creado un nuevo curso", "success");
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }
            }
            else // Editar
            {
                try
                {
                    var cursoEncontrado = _DBContext.Cursos.FirstOrDefault(c => c.IdCurso == model.IdCurso);

                    if (cursoEncontrado != null)
                    {
                        cursoEncontrado.NombreCurso = model.NombreCurso;
                        _DBContext.Cursos.Update(cursoEncontrado);
                        _DBContext.SaveChanges();

                        AlertUtil.SetAlert(this, "¡Éxito!", "Se ha editado el curso", "success");
                    }
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }
            }

            return RedirectToAction("Curso");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult CambioEstadoCurso(int idCurso)
        {
            try
            {
                var cursoEncontrado = _DBContext.Cursos.FirstOrDefault(c => c.IdCurso == idCurso);
                if (cursoEncontrado != null)
                {
                    cursoEncontrado.EstadoCurso = !cursoEncontrado.EstadoCurso;
                    _DBContext.Cursos.Update(cursoEncontrado);
                    _DBContext.SaveChanges();

                    string mensaje = cursoEncontrado.EstadoCurso
                        ? "El curso ha sido activado." : "El curso ha sido desactivado.";
                    AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }
            return RedirectToAction("Curso");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult EliminarCurso(int idCurso)
        {
            try
            {
                var cursoEncontrado = _DBContext.Cursos.FirstOrDefault(c => c.IdCurso == idCurso);
                if (cursoEncontrado != null)
                {
                    _DBContext.Cursos.Remove(cursoEncontrado);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", $"Se ha eliminado de forma definitiva el curso de la Base de Datos.", "success", true);
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"No se puede eliminar el curso porque está relacionado con otros registros.", "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Curso");
        }


        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Semestre(int? page, int? opcion, string busqueda, int? idSemestre)
        {

            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Semestres.AsQueryable();

            if (User.IsInRole("2"))
                lista = lista.Where(s => s.EstadoSemestre).AsQueryable();

            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            SemestreVM.AccionSemestre eSemestre = null;

            if (idSemestre.HasValue)
            {
                if (idSemestre != 0)
                {
                    var jornada = _DBContext.Semestres.FirstOrDefault(s => s.IdSemestre == idSemestre.Value);

                    if (jornada != null)
                    {
                        eSemestre = new SemestreVM.AccionSemestre
                        {
                            IdSemestre = jornada.IdSemestre,
                            NombreSemestre = jornada.NombreSemestre,
                        };
                    }
                }
                else
                {
                    eSemestre = new SemestreVM.AccionSemestre();
                }
            }

            var model = new SemestreVM.listaVM
            {
                oSemestre = pagedList,
                Accion = eSemestre
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult AccionSemestre(SemestreVM.AccionSemestre model)
        {

            if (!ModelState.IsValid)
            {
                var lista = _DBContext.Semestres.AsQueryable();

                if (User.IsInRole("2"))
                {
                    lista = lista.Where(j => j.EstadoSemestre).AsQueryable();
                }

                var pagedList = lista.ToPagedList(1, 10);

                var vm = new SemestreVM.listaVM
                {
                    oSemestre = pagedList,
                    Accion = model
                };
                return View("Semestre", vm);
            }

            if (model.IdSemestre == 0)//Guardar
            {
                try
                {
                    var nuevaSemestre = new Semestre
                    {
                        NombreSemestre = model.NombreSemestre,
                        EstadoSemestre = true
                    };

                    _DBContext.Semestres.Add(nuevaSemestre);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Exito!", "Se a creado una nuevo semestre", "success");
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }

            }
            else //Editar
            {

                try
                {
                    var semestreEncontrado = _DBContext.Semestres.FirstOrDefault(s => s.IdSemestre == model.IdSemestre);

                    if (semestreEncontrado != null)
                    {
                        semestreEncontrado.NombreSemestre = model.NombreSemestre;
                        _DBContext.Semestres.Update(semestreEncontrado);
                        _DBContext.SaveChanges();

                        AlertUtil.SetAlert(this, "¡Exito!", "Se a editado el semestre", "success");
                    }
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }
            }

            return RedirectToAction("Semestre");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult CambioEstadoSemestre(int idSemestre)
        {
            try
            {
                var semestreEncontrada = _DBContext.Semestres.FirstOrDefault(s => s.IdSemestre == idSemestre);
                if (semestreEncontrada != null)
                {
                    semestreEncontrada.EstadoSemestre = !semestreEncontrada.EstadoSemestre;
                    _DBContext.Semestres.Update(semestreEncontrada);
                    _DBContext.SaveChanges();

                    // Mensaje según el nuevo estado
                    string mensaje = semestreEncontrada.EstadoSemestre
                        ? "El semestre ha sido activado." : "El semestre ha sido desactivado.";
                    AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }
            return RedirectToAction("Semestre");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult EliminarSemestre(int idSemestre)
        {
            try
            {
                var semestreEncontrado = _DBContext.Semestres.FirstOrDefault(j => j.IdSemestre == idSemestre);
                if (semestreEncontrado != null)
                {
                    _DBContext.Semestres.Remove(semestreEncontrado);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", $"Se ha eliminado de forma definitiva el semstre de la Base de Datos.", "success", true);
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"No se puede eliminar el semestre porque está relacionado con otros registros.", "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Semestre");
        }

        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Jornada(int? page, int? opcion, string busqueda, int? idJornada)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Jornada.AsQueryable();

            if (User.IsInRole("2"))         
                 lista = lista.Where(j => j.EstadoJornada).AsQueryable();
            
            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            JornadaVM.AccionJornada eJornada = null;

            if (idJornada.HasValue)
            {
                if (idJornada != 0)
                {
                    var jornada = _DBContext.Jornada.FirstOrDefault(j => j.IdJornada == idJornada.Value);

                    if (jornada != null)
                    {
                        eJornada = new JornadaVM.AccionJornada
                        {
                            IdJornada = jornada.IdJornada,
                            NombreJornada = jornada.NombreJornada,     
                        };
                    }
                }
                else
                {
                    eJornada = new JornadaVM.AccionJornada();
                }
            }

            var model = new JornadaVM.listaVM
            {
                oJornada = pagedList,
                Accion = eJornada
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult AccionJornada(JornadaVM.AccionJornada model)
        {

            if (!ModelState.IsValid)
            {
                var lista = _DBContext.Jornada.AsQueryable();

                if (User.IsInRole("2"))
                {
                    lista = lista.Where(j => j.EstadoJornada).AsQueryable();
                }

                var pagedList = lista.ToPagedList(1, 10);

                var vm = new JornadaVM.listaVM
                {
                    oJornada = pagedList,
                    Accion = model
                };
                return View("Jornada", vm);
            }

            if(model.IdJornada == 0)//Guardar
            {
                try
                {
                    var nuevaJornada = new Jornadum
                    {
                        NombreJornada = model.NombreJornada,
                        EstadoJornada = true
                    };

                    _DBContext.Add(nuevaJornada);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Exito!", "Se a creado una nueva jornada", "success");
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }

            }
            else //Editar
            {

                try
                {
                    var jornadaEncontrada = _DBContext.Jornada.FirstOrDefault(j => j.IdJornada == model.IdJornada);

                    if (jornadaEncontrada != null)
                    {
                        jornadaEncontrada.NombreJornada = model.NombreJornada;
                        _DBContext.Jornada.Update(jornadaEncontrada);
                        _DBContext.SaveChanges();

                        AlertUtil.SetAlert(this, "¡Exito!", "Se a editado una jornada", "success");
                    }
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }
            }

                return RedirectToAction("Jornada");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult CambioEstadoJornada(int idJornada)
        {
            try
            {
                var jornadaEncontrada = _DBContext.Jornada.FirstOrDefault(j => j.IdJornada == idJornada);
                if (jornadaEncontrada != null)
                {
                    jornadaEncontrada.EstadoJornada = !jornadaEncontrada.EstadoJornada;
                    _DBContext.Jornada.Update(jornadaEncontrada);
                    _DBContext.SaveChanges();

                    // Mensaje según el nuevo estado
                    string mensaje = jornadaEncontrada.EstadoJornada
                        ? "El jornada ha sido activado." : "El jornada ha sido desactivado.";
                    AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }
            return RedirectToAction("Jornada");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult EliminarJornada(int idJornada)
        {
            try
            {
                var jornadaEncontrada = _DBContext.Jornada.FirstOrDefault(j => j.IdJornada == idJornada);
                if (jornadaEncontrada != null)
                {
                    _DBContext.Jornada.Remove(jornadaEncontrada);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", $"Se ha eliminado de forma definitiva la jornada de la Base de Datos.", "success", true);
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"No se puede eliminar la jornada porque está relacionado con otros registros.", "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Jornada");
        }
    }
}
