using Microsoft.AspNetCore.Authorization;

using CongressSystem.Models;
using CongressSystem.Services;
using CongressSystem.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;
using CongressSystem.ViewModels;


namespace CongressSystem.Controllers
{

    [Authorize]
    public class CongressController : Controller
    {
        public readonly CongressSystemContext _DBContext;
        private readonly DbMetadataService _metadataService;

        [ActivatorUtilitiesConstructor]
        public CongressController(CongressSystemContext context, DbMetadataService metadataService)
        {
            _DBContext = context;
            _metadataService = metadataService;
        }
        

        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Congresista(int? page, string busqueda, int? idCongresista)
        {
            ViewBag.Abreviaturas = _DBContext.Abreviaturas
                .Select(r => new SelectListItem
                {
                    Value = r.CodigoAbreviatura.ToString(),
                    Text = r.Abreviatura1
                }).ToList();

            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Congresista.Include(c => c.CodigoAbreviaturaNavigation).AsQueryable();

            if (!string.IsNullOrEmpty(busqueda))
                lista = lista.Where(p => p.NombresCongresista.Contains(busqueda));

            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            CongresistaVM.AccionCongresista eCongresista = null;

            if (idCongresista.HasValue)
            {
                if (idCongresista != 0)
                {
                    var congresista = _DBContext.Congresista.FirstOrDefault(p => p.CodigoCongresista == idCongresista.Value);
                    if (congresista != null)
                    {
                        eCongresista = new CongresistaVM.AccionCongresista
                        {
                            CodigoCongresista = congresista.CodigoCongresista,
                            CodigoAbreviatura = congresista.CodigoAbreviatura,
                            NombresCongresista = congresista.NombresCongresista,
                            BiografiaCongresista = congresista.BiografiaCongresista,
                            ProfesionConferencista = congresista.ProfesionConferencista,
                            FotoCongresista = congresista.FotoCongresista
                        };
                    }
                }
                else
                {
                    eCongresista = new CongresistaVM.AccionCongresista();
                }
            }

            var model = new CongresistaVM.listaVM
            {
                oCongresista = pagedList,
                Accion = eCongresista
            };

            ViewBag.Busqueda = busqueda;

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult AccionCongresista(CongresistaVM.AccionCongresista model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Abreviaturas = _DBContext.Abreviaturas
                    .Select(r => new SelectListItem
                    {
                        Value = r.CodigoAbreviatura.ToString(),
                        Text = r.Abreviatura1
                    }).ToList();

                var lista = _DBContext.Congresista.Include(c => c.CodigoAbreviaturaNavigation).AsQueryable();
                var pagedList = lista.ToPagedList(1, 10);

                var vm = new CongresistaVM.listaVM
                {
                    oCongresista = pagedList,
                    Accion = model
                };

                return View("Congresista", vm);
            }

            if (model.CodigoCongresista == 0)
            {
                // Crear nuevo congresista
                var nuevoCongresista = new Congresistum
                {
                    CodigoAbreviatura = model.CodigoAbreviatura,
                    NombresCongresista = model.NombresCongresista,
                    BiografiaCongresista = model.BiografiaCongresista,
                    ProfesionConferencista = model.ProfesionConferencista,
                    EstadoCongresista = true,
                    FotoCongresista = model.FotoArchivo != null ? ConvertirABytes(model.FotoArchivo) : null,
                };

                _DBContext.Congresista.Add(nuevoCongresista);
                _DBContext.SaveChanges();

                AlertUtil.SetAlert(this, "¡Éxito!", "Se ha creado un congresista nuevo", "success");
            }
            else
            {
                // Editar congresista existente
                var congresistaEncontrado = _DBContext.Congresista.FirstOrDefault(c => c.CodigoCongresista == model.CodigoCongresista);
                if (congresistaEncontrado != null)
                {
                    congresistaEncontrado.CodigoAbreviatura = model.CodigoAbreviatura;
                    congresistaEncontrado.NombresCongresista = model.NombresCongresista;
                    congresistaEncontrado.BiografiaCongresista = model.BiografiaCongresista;
                    congresistaEncontrado.ProfesionConferencista = model.ProfesionConferencista;

                    if (model.FotoArchivo != null && model.FotoArchivo.Length > 0)
                    {
                        congresistaEncontrado.FotoCongresista = ConvertirABytes(model.FotoArchivo);
                    }

                    _DBContext.Congresista.Update(congresistaEncontrado);
                    _DBContext.SaveChanges();
                    AlertUtil.SetAlert(this, "¡Éxito!", "Se ha editado al congresista.", "success");
                }
            }

            return RedirectToAction("Congresista");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult CambioEstadoCongresista(int idCongresista)
        {
            try
            {
                var congresistaEncontrado = _DBContext.Congresista.FirstOrDefault(c => c.CodigoCongresista == idCongresista);
                if (congresistaEncontrado != null)
                {
                    congresistaEncontrado.EstadoCongresista = !congresistaEncontrado.EstadoCongresista;
                    _DBContext.Congresista.Update(congresistaEncontrado);
                    _DBContext.SaveChanges();

                    string mensaje = congresistaEncontrado.EstadoCongresista
                        ? "El congresista ha sido activado." : "El congresista ha sido desactivado.";
                    AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }
            return RedirectToAction("Congresista");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult EliminarCongresista(int idCongresista)
        {
            try
            {
                var congresistaEncontrado = _DBContext.Congresista.FirstOrDefault(c => c.CodigoCongresista == idCongresista);
                if (congresistaEncontrado != null)
                {
                    _DBContext.Congresista.Remove(congresistaEncontrado);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", $"Se ha eliminado de forma definitiva el congresista de la Base de Datos.", "success", true);
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"No se puede eliminar el congresista porque está relacionado con otros registros.", "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Congresista");
        }

        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Congreso(int? page, string busqueda, int? idCongreso)
        {
            ViewBag.Ciclos = _DBContext.Ciclos
                .Where(c => c.EstadoCiclo)
                .Select(r => new SelectListItem
                {
                    Value = r.IdCiclo.ToString(),
                    Text = r.NombreCiclo
                }).ToList();

            int pageNumber = page ?? 1;
            int pageSize = 5;

            var lista = _DBContext.Congresos.Include(c => c.IdCicloNavigation).AsQueryable();

            if (!string.IsNullOrEmpty(busqueda))
                lista = lista.Where(p => p.TituloCongreso.Contains(busqueda));

            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            // Obtener IDs de congresos de la página actual
            var congresosIds = pagedList.Select(c => c.IdCongreso).ToList();

            // CALCULAR PROMEDIOS EN LA BASE DE DATOS solo para congresos de esta página
            var promedios = _DBContext.Asistencia
                .Where(a => a.Calificacion.HasValue && congresosIds.Contains(a.CodigoExpoCarreraNavigation.CodigoExposicionNavigation.IdCongreso))
                .GroupBy(a => a.CodigoExpoCarreraNavigation.CodigoExposicionNavigation.IdCongreso)
                .Select(g => new
                {
                    CongresoId = g.Key,
                    Promedio = g.Average(a => a.Calificacion.Value)
                })
                .ToDictionary(x => x.CongresoId, x => (decimal)x.Promedio);

            //congresos sin calificaciones tengan promedio 0
            foreach (var id in congresosIds)
            {
                if (!promedios.ContainsKey(id))
                    promedios[id] = 0;
            }

            CongresoVM.AccionCongreso eCongreso = null;

            if (idCongreso.HasValue)
            {
                if (idCongreso != 0)
                {

                    var congreso = _DBContext.Congresos.FirstOrDefault(p => p.IdCongreso == idCongreso.Value);
                    if (congreso != null)
                    {
                        eCongreso = new CongresoVM.AccionCongreso
                        {
                            IdCongreso = congreso.IdCongreso,
                            IdCiclo = congreso.IdCiclo,
                            TituloCongreso = congreso.TituloCongreso,
                            SubtituloCongreso = congreso.SubtituloCongreso,
                            FechaInicio = congreso.FechaInicio,
                            FechaFin = congreso.FechaFin,
                            DescripcionCongreso = congreso.DescripcionCongreso,
                            LugarCongreso = congreso.LugarCongreso,
                            LogoCongreso = congreso.LogoCongreso,
                            DetalleFecha = congreso.DetalleFecha,
                            FotoDescripcion = congreso.FotoDescripcion
                        };
                    }
                }
                else
                {
                    eCongreso = new CongresoVM.AccionCongreso();
                }
            }

            var model = new CongresoVM.listaVM
            {
                oCongreso = pagedList,
                Accion = eCongreso,

            };

            ViewBag.Promedios = promedios;
            ViewBag.Busqueda = busqueda;
            ViewBag.ColumnLimits = _metadataService.GetColumnLengths("Congreso");

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult AccionCongreso(CongresoVM.AccionCongreso model)
        {
            var limits = _metadataService.GetColumnLengths("Congreso");
            int maxTitulo = limits.GetValueOrDefault("titulo_congreso", 50);
            int maxLugar = limits.GetValueOrDefault("lugar_congreso", 80);
            int maxSubtitulo = limits.GetValueOrDefault("subtitulo_congreso", 200);
            int maxDescripcion = limits.GetValueOrDefault("descripcion_congreso", 500);

            if (model.LugarCongreso != null && model.LugarCongreso.Length > maxLugar)
            {
                ModelState.AddModelError("LugarCongreso", $"El lugar no puede superar los {maxLugar} caracteres.");
            }

            if (model.TituloCongreso != null && model.TituloCongreso.Length > maxTitulo)
            {
                ModelState.AddModelError("TituloCongreso", $"El título no puede superar los {maxTitulo} caracteres.");
            }

            if (model.SubtituloCongreso != null && model.SubtituloCongreso.Length > maxSubtitulo)
            {
                ModelState.AddModelError("SubtituloCongreso", $"El subtítulo no puede superar los {maxSubtitulo} caracteres.");
            }

            if (model.DescripcionCongreso != null && model.DescripcionCongreso.Length > maxDescripcion)
            {
                ModelState.AddModelError("DescripcionCongreso", $"La descripción no puede superar los {maxDescripcion} caracteres.");
            }

            if (!ModelState.IsValid)
            {
                var primerError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Revise los campos ingresados.";
                AlertUtil.SetAlert(this, "¡Error de validación!", primerError, "error");

                ViewBag.ColumnLimits = limits;
                ViewBag.Ciclos = _DBContext.Ciclos.Where(c => c.EstadoCiclo)
                    .Select(r => new SelectListItem { Value = r.IdCiclo.ToString(), Text = r.NombreCiclo }).ToList();

                var lista = _DBContext.Congresos.Include(c => c.IdCicloNavigation).AsQueryable();
                var pagedList = lista.ToPagedList(1, 5);

                var congresosIds = pagedList.Select(c => c.IdCongreso).ToList();
                var promedios = _DBContext.Asistencia
                    .Where(a => a.Calificacion.HasValue && congresosIds.Contains(a.CodigoExpoCarreraNavigation.CodigoExposicionNavigation.IdCongreso))
                    .GroupBy(a => a.CodigoExpoCarreraNavigation.CodigoExposicionNavigation.IdCongreso)
                    .Select(g => new
                    {
                        CongresoId = g.Key,
                        Promedio = g.Average(a => a.Calificacion.Value)
                    })
                    .ToDictionary(x => x.CongresoId, x => (decimal)x.Promedio);

                foreach (var id in congresosIds)
                {
                    if (!promedios.ContainsKey(id))
                        promedios[id] = 0;
                }

                ViewBag.Promedios = promedios;

                var vm = new CongresoVM.listaVM
                {
                    oCongreso = pagedList,
                    Accion = model
                };

                return View("Congreso", vm);
            }

            try
            {
                if (model.IdCongreso == 0)
                {
                    // Crear nuevo congreso
                    var nuevoCongreso = new Congreso
                    {
                        IdCiclo = model.IdCiclo,
                        TituloCongreso = model.TituloCongreso,
                        SubtituloCongreso = model.SubtituloCongreso,
                        FechaInicio = model.FechaInicio,
                        FechaFin = model.FechaFin,
                        DescripcionCongreso = model.DescripcionCongreso,
                        LugarCongreso = model.LugarCongreso,
                        EstadoCongreso = true,
                        DetalleFecha = model.DetalleFecha,
                        LogoCongreso = model.LogoArchivo != null ? ConvertirABytes(model.LogoArchivo) : null,
                        FotoDescripcion = model.FotoDescripcionArchivo != null ? ConvertirABytes(model.FotoDescripcionArchivo) : null
                    };

                    _DBContext.Congresos.Add(nuevoCongreso);
                    _DBContext.SaveChanges();
                    AlertUtil.SetAlert(this, "¡Éxito!", "Se ha creado un congreso nuevo", "success");
                }
                else
                {
                    // Editar congreso existente
                    var congresoEncontrado = _DBContext.Congresos.FirstOrDefault(c => c.IdCongreso == model.IdCongreso);
                    if (congresoEncontrado != null)
                    {
                        congresoEncontrado.IdCiclo = model.IdCiclo;
                        congresoEncontrado.TituloCongreso = model.TituloCongreso;
                        congresoEncontrado.SubtituloCongreso = model.SubtituloCongreso;
                        congresoEncontrado.FechaInicio = model.FechaInicio;
                        congresoEncontrado.FechaFin = model.FechaFin;
                        congresoEncontrado.DescripcionCongreso = model.DescripcionCongreso;
                        congresoEncontrado.LugarCongreso = model.LugarCongreso;
                        congresoEncontrado.DetalleFecha = model.DetalleFecha;

                        if (model.LogoArchivo != null && model.LogoArchivo.Length > 0)
                        {
                            using (var ms = new MemoryStream())
                            {
                                model.LogoArchivo.CopyTo(ms);
                                congresoEncontrado.LogoCongreso = ms.ToArray();
                            }
                        }

                        if (model.FotoDescripcionArchivo != null && model.FotoDescripcionArchivo.Length > 0)
                        {
                            using (var ms = new MemoryStream())
                            {
                                model.FotoDescripcionArchivo.CopyTo(ms);
                                congresoEncontrado.FotoDescripcion = ms.ToArray();
                            }
                        }

                        _DBContext.Congresos.Update(congresoEncontrado);
                        _DBContext.SaveChanges();
                        AlertUtil.SetAlert(this, "¡Éxito!", "Se ha editado el congreso.", "success");
                    }
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error al guardar!", "No se pudo guardar la información. Verifique que los campos no excedan la longitud máxima.", "error");
            }

            return RedirectToAction("Congreso");
        }

        private byte[] ConvertirABytes(IFormFile archivo)
        {
            using (var ms = new MemoryStream())
            {
                archivo.CopyTo(ms);
                return ms.ToArray();
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult CambioEstadoCongreso(int idCongreso)
        {
            try
            {
                var congresoEncontrado = _DBContext.Congresos.FirstOrDefault(c => c.IdCongreso == idCongreso);
                if (congresoEncontrado != null)
                {
                    congresoEncontrado.EstadoCongreso = !congresoEncontrado.EstadoCongreso;
                    _DBContext.Congresos.Update(congresoEncontrado);
                    _DBContext.SaveChanges();

                    string mensaje = congresoEncontrado.EstadoCongreso
                        ? "El congreso ha sido activado." : "El congreso ha sido desactivado.";
                    AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }
            return RedirectToAction("Congreso");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult EliminarCongreso(int idCongreso)
        {
            try
            {
                var congresoEncontrado = _DBContext.Congresos.FirstOrDefault(c => c.IdCongreso == idCongreso);
                if (congresoEncontrado != null)
                {
                    _DBContext.Congresos.Remove(congresoEncontrado);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", $"Se ha eliminado de forma definitiva el congreso de la Base de Datos.", "success", true);
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"No se puede eliminar el congreso porque está relacionado con otros registros.", "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Congreso");
        }


        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Conferencia(int? page, int? opcion, string busqueda, int? idConferencia)
        {
            int pageNumber = page ?? 1;
            int pageSize = 12;

            var lista = _DBContext.Exposicions.Include(e => e.CodigoCongresistaNavigation).AsQueryable();


            if (opcion.HasValue)
                lista = lista.Where(e => e.IdCongreso == opcion.Value);

            if (User.IsInRole("2"))
                lista = lista.Where(e => e.EstadoExposicion);


            if (!string.IsNullOrEmpty(busqueda))
                lista = lista.Where(e => e.NombreExposicion.Contains(busqueda));

            var pagedList = lista.OrderByDescending(e => e.CodigoExposicion)
                                 .ToPagedList(pageNumber, pageSize);

            ExposicionVM.AccionExposicion eConferencia = null;

            if (idConferencia.HasValue)
            {
                if (idConferencia.Value != 0)
                {
                    var conferencia = _DBContext.Exposicions.FirstOrDefault(c => c.CodigoExposicion == idConferencia.Value);

                    if (conferencia != null)
                    {
                        eConferencia = new ExposicionVM.AccionExposicion
                        {
                            CodigoExposicion = conferencia.CodigoExposicion,
                            IdCongreso = conferencia.IdCongreso,
                            CodigoCongresista = conferencia.CodigoCongresista,
                            NombreExposicion = conferencia.NombreExposicion,
                            FechaExposicion = DateOnly.FromDateTime(conferencia.FechaExposicion),
                            HoraExposicion = TimeOnly.FromDateTime(conferencia.FechaExposicion),
                            SalaExposicion = conferencia.SalaExposicion,
                        };
                    }
                }
                else
                {
                    eConferencia = new ExposicionVM.AccionExposicion();
                }
            }

            var model = new ExposicionVM.ListaVM
            {
                oExposicion = pagedList,
                Accion = eConferencia
            };

            var congresos = _DBContext.Congresos
                                      .Where(f => f.EstadoCongreso)
                                      .Include(c => c.IdCicloNavigation)
                                      .ToList();


            ViewBag.Congresos = new SelectList(congresos, "IdCongreso", "TituloCongreso", opcion);
            ViewBag.Busqueda = busqueda ?? "";

            ViewBag.CongresoAccion = _DBContext.Congresos.Where(c => c.EstadoCongreso)
            .Select(r => new SelectListItem { Value = r.IdCongreso.ToString(), Text = r.TituloCongreso })
            .ToList();

            ViewBag.Congresista = _DBContext.Congresista.Where(c => c.EstadoCongresista)
                .Include(c => c.CodigoAbreviaturaNavigation)
            .Select(r => new SelectListItem { Value = r.CodigoCongresista.ToString(), Text = r.CodigoAbreviaturaNavigation.Abreviatura1 + r.NombresCongresista })
            .ToList();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult AccionConferencia(ExposicionVM.AccionExposicion model, int? opcion)
        {

            if (!ModelState.IsValid)
            {
                // recragar lista de paginacion
                var lista = _DBContext.Exposicions.Include(e => e.CodigoCongresistaNavigation).AsQueryable();

                if (opcion.HasValue)
                    lista = lista.Where(e => e.IdCongreso == opcion.Value);

                if (User.IsInRole("2"))
                    lista = lista.Where(e => e.EstadoExposicion);

                var pagedList = lista.ToPagedList(1, 12);

                var vm = new ExposicionVM.ListaVM
                {
                    oExposicion = pagedList,
                    Accion = model
                };

                var congresos = _DBContext.Congresos
                                      .Where(f => f.EstadoCongreso)
                                      .Include(c => c.IdCicloNavigation)
                                      .ToList();

                ViewBag.Congresos = new SelectList(congresos, "IdCongreso", "TituloCongreso", opcion);

                ViewBag.CongresoAccion = _DBContext.Congresos.Where(c => c.EstadoCongreso)
                .Select(r => new SelectListItem { Value = r.IdCongreso.ToString(), Text = r.TituloCongreso })
                .ToList();

                ViewBag.Congresista = _DBContext.Congresista.Where(c => c.EstadoCongresista)
                    .Include(c => c.CodigoAbreviaturaNavigation)
                .Select(r => new SelectListItem { Value = r.CodigoCongresista.ToString(), Text = r.CodigoAbreviaturaNavigation.Abreviatura1 + r.NombresCongresista })
                .ToList();

                return View("Conferencia", vm);
            }

            if (model.CodigoExposicion == 0)
            {
                //nuevo
                try
                {
                    var nuevoCongreso = new Exposicion
                    {
                        IdCongreso = model.IdCongreso,
                        CodigoCongresista = model.CodigoCongresista,
                        NombreExposicion = model.NombreExposicion,
                        FechaExposicion = model.FechaExposicion.ToDateTime(model.HoraExposicion),
                        SalaExposicion = model.SalaExposicion,
                        EstadoExposicion = true
                    };

                    _DBContext.Exposicions.Add(nuevoCongreso);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", "Se ha creado una nueva conferencia", "success");
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }
            }
            else
            {
                //editar
                try
                {
                    var existente = _DBContext.Exposicions.FirstOrDefault(x => x.CodigoExposicion == model.CodigoExposicion);
                    if (existente != null)
                    {
                        existente.IdCongreso = model.IdCongreso;
                        existente.CodigoCongresista = model.CodigoCongresista;
                        existente.NombreExposicion = model.NombreExposicion;
                        existente.FechaExposicion = model.FechaExposicion.ToDateTime(model.HoraExposicion);
                        existente.SalaExposicion = model.SalaExposicion;

                        _DBContext.Exposicions.Update(existente);
                        _DBContext.SaveChanges();
                        AlertUtil.SetAlert(this, "¡Éxito!", "Se ha editado una conferencia", "success");
                    }
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }
            }

            return RedirectToAction("Conferencia", new { opcion });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult CambioEstadoConferencia(int idConferencia)
        {
            try
            {
                var conferenciaEncontrada = _DBContext.Exposicions
                    .FirstOrDefault(c => c.CodigoExposicion == idConferencia);

                if (conferenciaEncontrada != null)
                {
                    conferenciaEncontrada.EstadoExposicion = !conferenciaEncontrada.EstadoExposicion;
                    _DBContext.Exposicions.Update(conferenciaEncontrada);
                    _DBContext.SaveChanges();

                    string mensaje = conferenciaEncontrada.EstadoExposicion
                        ? "La conferencia ha sido activada."
                        : "La conferencia ha sido desactivada.";

                    AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Conferencia");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult EliminarConferencia(int idConferencia)
        {
            try
            {
                var conferenciaEncontrada = _DBContext.Exposicions
                    .FirstOrDefault(c => c.CodigoExposicion == idConferencia);

                if (conferenciaEncontrada != null)
                {
                    _DBContext.Exposicions.Remove(conferenciaEncontrada);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!",
                        $"Se ha eliminado de forma definitiva la conferencia de la Base de Datos.",
                        "success", true);
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                AlertUtil.SetAlert(this, "¡Error!",
                    "No se puede eliminar la conferencia porque está relacionada con otros registros.",
                    "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Conferencia");
        }



        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult ConferenciaCarrera(int idConferencia, int? page)
        {

            var conferencia = _DBContext.Exposicions
                .Include(c => c.CodigoCongresistaNavigation)
                .FirstOrDefault(c => c.CodigoExposicion == idConferencia);

            if (conferencia == null)
            {
                return RedirectToAction("Conferencia");
            }

            // Obtener carreras participantes
            var carrerasQuery = _DBContext.ExposicionCarreras
                .Include(ec => ec.IdCarreraNavigation)
                .Where(ec => ec.CodigoExposicion == idConferencia)
                .OrderBy(ec => ec.CodigoExpoCarrera);

            int pageNumber = page ?? 1;
            int pageSize = 10;
            var carrerasPaged = carrerasQuery.ToPagedList(pageNumber, pageSize);

            var facultades = _DBContext.Facultads.Where(f => f.EstadoFacultad).ToList();
            ViewBag.Facultades = new SelectList(facultades, "IdFacultad", "NombreFacultad");

            // Construir el ViewModel
            var vm = new ConferenciaCarreraVM
            {
                oConferencia = conferencia,
                Carreras = carrerasPaged
            };

            ViewBag.IdConferencia = idConferencia;

            return View(vm);
        }

        [HttpGet]
        public JsonResult GetCarreras(int facultadId, int idConferencia)
        {

            var carrerasAsignadas = _DBContext.ExposicionCarreras
                                       .Where(ec => ec.CodigoExposicion == idConferencia)
                                       .Select(ec => ec.IdCarrera)
                                       .ToList();

            var carrerasDisponibles = _DBContext.Carreras
                                        .Where(c => c.IdFacultad == facultadId && !carrerasAsignadas.Contains(c.IdCarrera))
                                        .Select(c => new { c.IdCarrera, c.NombreCarrera })
                                        .ToList();

            return Json(carrerasDisponibles);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult Participantes(int idConferencia, int carreraId)
        {
            try
            {
                if (carreraId <= 0)
                {
                    AlertUtil.SetAlert(this, "¡Error!", "Debe ingresar todo los campos.", "warning", timer: 1500);
                    return RedirectToAction("ConferenciaCarrera", new { idConferencia = idConferencia });
                }

                var nuevo = new ExposicionCarrera
                {
                    CodigoExposicion = idConferencia,
                    IdCarrera = carreraId,
                    EstadoExpoCarrera = true
                };

                _DBContext.ExposicionCarreras.Add(nuevo);
                _DBContext.SaveChanges();

            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("ConferenciaCarrera", new { idConferencia = idConferencia });

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult CambioEstadoConferenciaCarrera(int idExpoCarrera, int idConferencia)
        {
            try
            {
                var registro = _DBContext.ExposicionCarreras
                    .FirstOrDefault(ec => ec.CodigoExpoCarrera == idExpoCarrera);

                if (registro != null)
                {
                    registro.EstadoExpoCarrera = !registro.EstadoExpoCarrera;
                    _DBContext.ExposicionCarreras.Update(registro);
                    _DBContext.SaveChanges();

                    string mensaje = registro.EstadoExpoCarrera
                        ? "La participación ha sido activada."
                        : "La participación ha sido desactivada.";

                    AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("ConferenciaCarrera", new { idConferencia = idConferencia });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult EliminarConferenciaCarrera(int idExpoCarrera, int idConferencia)
        {
            try
            {
                var registro = _DBContext.ExposicionCarreras
                    .FirstOrDefault(ec => ec.CodigoExpoCarrera == idExpoCarrera);

                if (registro != null)
                {
                    _DBContext.ExposicionCarreras.Remove(registro);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!",
                        "La participación de esta carrera ha sido eliminada de forma definitiva.",
                        "success", true);
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                AlertUtil.SetAlert(this, "¡Error!",
                    "No se puede eliminar esta participación porque está relacionada con otros registros.",
                    "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("ConferenciaCarrera", new { idConferencia = idConferencia });
        }


        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Comentario(int idConferencia, int? page)
        {
            var conferencia = _DBContext.Exposicions
                .Include(c => c.CodigoCongresistaNavigation)
                .FirstOrDefault(c => c.CodigoExposicion == idConferencia);

            if (conferencia == null) return RedirectToAction("Conferencia");

            // Consulta de comentarios
            var comentariosQuery = _DBContext.Asistencia
                .Where(a => a.Comentario != null
                    && a.CodigoExpoCarreraNavigation.CodigoExposicion == idConferencia
                    && a.CodigoExpoCarreraNavigation.EstadoExpoCarrera
                    && a.CodigoExpoCarreraNavigation.CodigoExposicionNavigation.EstadoExposicion)
                .OrderBy(ec => ec.CodigoAsistencia);

            // Paginación
            int pageNumber = page ?? 1;
            int pageSize = 10;
            var comentariosPaged = comentariosQuery.ToPagedList(pageNumber, pageSize);

            var todasCalificaciones = _DBContext.Asistencia
                .Where(a => a.CodigoExpoCarreraNavigation.CodigoExposicion == idConferencia)
                .Select(a => a.Calificacion)
                .Where(c => c.HasValue)
                .Select(c => (int)c.Value)
                .ToList();


            var vm = new ComentariosVM
            {
                oConferencia = conferencia,
                comentarios = comentariosPaged,
                TodasCalificaciones = todasCalificaciones
            };



            return View(vm);
        }




        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Ticket(int? page, int? idCongreso, string busqueda)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Tickets.Where(t => t.CodigoTicket != 3).AsQueryable();

            //lista segun congreso
            if (idCongreso.HasValue)
                lista = lista.Where(t => t.IdCongreso == idCongreso.Value);

            //filtro segun input buscar
            if (!string.IsNullOrEmpty(busqueda))
                lista = lista.Where(t => t.Ticket1.Contains(busqueda));

            var pagedList = lista.OrderByDescending(t => t.CodigoTicket)
                                 .ToPagedList(pageNumber, pageSize);

            //lista todos los congresos
            var congresos = _DBContext.Congresos
                .Where(f => f.EstadoCongreso)
                .Include(c => c.IdCicloNavigation)
                .ToList();

            ViewBag.Congresos = new SelectList(congresos, "IdCongreso", "TituloCongreso", idCongreso);

            //copia de elementos a buscar
            ViewBag.Busqueda = busqueda ?? "";
            ViewBag.IdCongresoSeleccionado = idCongreso;

            //select del modal
            ViewBag.CongresoSesionUnico = new SelectList(congresos, "IdCongreso", "TituloCongreso", idCongreso);

            return View(pagedList);
        }

        [Authorize(Roles = "1,2")]
        public IActionResult ExportarTickets(int idCongreso)
        {
            var tickets = _DBContext.Tickets
                .Where(t => t.IdCongreso == idCongreso && t.CodigoTicket != 3)
                .Select(t => new
                {
                    t.CodigoTicket,
                    t.Ticket1,
                    Estado = t.EstadoTicket ? "Registrado" : "Disponible"
                })
                .OrderBy(t => t.CodigoTicket)
                .ToList();

            var servicio = new ExportService();
            var propiedades = new List<string> { "CodigoTicket", "Ticket1", "Estado" };
            var archivo = servicio.ExportToExcel(tickets, propiedades, "Tickets");
            var nombreArchivo = $"Tickets_{DateTime.Now:MMdd}.xlsx";

            return File(archivo, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", nombreArchivo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public async Task<IActionResult> Ticket(int Cantidad)
        {
            try
            {
                var congreso = _DBContext.Congresos
                   .Where(c => c.EstadoCongreso == true)
                   .OrderByDescending(c => c.FechaInicio)
                   .FirstOrDefault();


                int? idCongresoActivo = congreso.IdCongreso;

                var tickets = new List<Ticket>();

                for (int i = 0; i < Cantidad; i++)
                {
                    string ticketTemporal = TicketUtil.GenerateTicketNumber(idCongresoActivo);
                    tickets.Add(new Ticket
                    {
                        IdCongreso = idCongresoActivo,
                        EstadoTicket = false,
                        Ticket1 = ticketTemporal
                    });
                }

                _DBContext.Tickets.AddRange(tickets);
                await _DBContext.SaveChangesAsync();

                foreach (var ticket in tickets)
                {
                    ticket.Ticket1 = ticket.Ticket1 + $"{ticket.CodigoTicket:D3}";
                }

                _DBContext.Tickets.UpdateRange(tickets);
                await _DBContext.SaveChangesAsync();

                AlertUtil.SetAlert(this, "¡Éxito!", $"Se han creado {Cantidad} tickets", "success");
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Ticket", "Congress");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarTicket(int idTicket)
        {
            try
            {
                var oTicket = await _DBContext.Tickets.FirstOrDefaultAsync(t => t.CodigoTicket == idTicket);

                if (oTicket != null)
                {
                    _DBContext.Tickets.Remove(oTicket);
                    await _DBContext.SaveChangesAsync();

                    AlertUtil.SetAlert(this, "¡Éxito!", "El ticket seleccionado ha sido eliminado correctamente.", "success");
                }
                else
                {
                    AlertUtil.SetAlert(this, "¡Aviso!", "El ticket no existe o ya fue eliminado.", "warning");
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"No se puede eliminar el ticket porque está relacionado con otros registros.", "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Ticket", "Congress");
        }

        [HttpGet]
        [Authorize(Roles = "1,2,3")]
        public IActionResult Asistencia(int? opcion, string busqueda)
        {
            var lista = new List<Asistencium>();

            if (!string.IsNullOrEmpty(busqueda))
            {
                var listaQuery = _DBContext.Asistencia
                  .Include(a => a.CodigoPersonaNavigation)
                      .ThenInclude(p => p.IdCarreraNavigation)
                  .Include(a => a.CodigoPersonaNavigation)
                      .ThenInclude(p => p.IdJornadaNavigation)
                  .Include(a => a.CodigoPersonaNavigation)
                      .ThenInclude(p => p.CodigoTicketNavigation)
                          .ThenInclude(t => t.IdCongresoNavigation)
                  .AsQueryable();

                switch (opcion)
                {
                    case 1:
                        listaQuery = listaQuery.Where(a => a.CodigoPersonaNavigation.CarnePersona.Contains(busqueda));
                        break;
                    case 2:
                        listaQuery = listaQuery.Where(a => a.CodigoPersonaNavigation.NombresPersona.Contains(busqueda));
                        break;
                    case 3:
                        listaQuery = listaQuery.Where(a => a.CodigoPersonaNavigation.CodigoTicketNavigation.Ticket1.Contains(busqueda));
                        break;
                }


                listaQuery = listaQuery.Where(a => a.CodigoPersonaNavigation.CodigoTicketNavigation.IdCongresoNavigation.EstadoCongreso == true);

                lista = listaQuery
                    .GroupBy(a => a.CodigoPersonaNavigation.CodigoPersona)
                    .Select(g => g.First())
                    .ToList();
            }

            ViewBag.OpcionSeleccionada = opcion;
            ViewBag.Busqueda = busqueda;

            return View(lista);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2,3")]
        public async Task<IActionResult> RealizarAsistencia(int idPersona)
        {
            try
            {
                var congreso = await _DBContext.Congresos
                .Where(c => c.EstadoCongreso)
                .OrderByDescending(c => c.FechaInicio)
                .FirstOrDefaultAsync();

                if (congreso == null)
                    return RedirectToAction("Asistencia", "Congress");

                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);

                var asistencias = await _DBContext.Asistencia
                    .Where(a => a.CodigoPersona == idPersona
                        && a.EstadoAsistencia == false
                        && a.CodigoExpoCarreraNavigation.CodigoExposicionNavigation.IdCongreso == congreso.IdCongreso
                        && (a.CodigoExpoCarreraNavigation.CodigoExposicionNavigation.FechaExposicion >= today
                        && a.CodigoExpoCarreraNavigation.CodigoExposicionNavigation.FechaExposicion < tomorrow)
                        && a.CodigoExpoCarreraNavigation.CodigoExposicionNavigation.IdCongresoNavigation.EstadoCongreso == true)
                    .ToListAsync();

                if (asistencias.Any())
                {
                    foreach (var a in asistencias)
                    {
                        a.EstadoAsistencia = true;
                        a.FechaAsistencia = DateTime.Now;
                    }
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", "Se asignaron la asistencias de las conferencias asigndas del dia de hoy.", "success", timer: 1500);
                }
                else
                {
                    AlertUtil.SetAlert(this, "¡Aviso!", "No hay conferencias asignadas para hoy o ya ha registrado su asistencia.", "info", timer: 2000);
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Asistencia", "Congress");
        }
    }
}