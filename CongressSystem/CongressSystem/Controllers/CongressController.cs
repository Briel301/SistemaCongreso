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

        public CongressController(CongressSystemContext context)
        {
            _DBContext = context;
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
                Accion = eCongreso
            };

            ViewBag.Busqueda = busqueda;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AccionCongreso(CongresoVM.AccionCongreso model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Ciclos = _DBContext.Ciclos.Where(c => c.EstadoCiclo)
                    .Select(r => new SelectListItem { Value = r.IdCiclo.ToString(), Text = r.NombreCiclo }).ToList();

                var lista = _DBContext.Congresos.Include(c => c.IdCicloNavigation).AsQueryable();
                var pagedList = lista.ToPagedList(1, 5);

                var vm = new CongresoVM.listaVM
                {
                    oCongreso = pagedList,
                    Accion = model
                };

                return View("Congreso", vm);
            }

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
        public IActionResult Conferencia(int? page)
        {
            int pageNumber = page ?? 1;
            int pageSize = 6;

            var exposiciones = _DBContext.Exposicions
                .Include(e => e.IdCongresoNavigation)
                .Include(e => e.CodigoCongresistaNavigation)
                .OrderBy(e => e.NombreExposicion)
                .ToPagedList(pageNumber, pageSize);

            var vm = new ExposicionVM
            {
                ListaExposiciones = exposiciones,
                oExposicion = new Exposicion()
                {
                    EstadoExposicion = true,
                    FechaExposicion = DateTime.Now
                },
                ListaCongresos = _DBContext.Congresos.ToList(),
                ListaCongresistas = _DBContext.Congresista.ToList(),
                ListaCarreras = _DBContext.ExposicionCarreras.ToList()
            };

            return View("Conferencia", vm);
        }

        // create post
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult Conferencia(ExposicionVM modelo)
        {
            try
            {
                var nuevaExposicion = new Exposicion
                {
                    IdCongreso = modelo.oExposicion.IdCongreso,
                    CodigoCongresista = modelo.oExposicion.CodigoCongresista,
                    NombreExposicion = modelo.oExposicion.NombreExposicion,
                    FechaExposicion = modelo.oExposicion.FechaExposicion,
                    SalaExposicion = modelo.oExposicion.SalaExposicion,
                    EstadoExposicion = true
                };

                _DBContext.Exposicions.Add(nuevaExposicion);
                _DBContext.SaveChanges();

                AlertUtil.SetAlert(this, "Éxito", "Se ha agregado una nueva exposición", "success", timer: 20000);
                return RedirectToAction(nameof(Conferencia));
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "Error", "Error al agregar la exposición: " + ex.Message, "error", timer: 20000);

                modelo.ListaCongresos = _DBContext.Congresos.ToList();
                modelo.ListaCongresistas = _DBContext.Congresista.ToList();
                modelo.ListaCarreras = _DBContext.ExposicionCarreras.ToList();

                return View("Conferencia", modelo);
            }
        }

        // edit post
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult EditarExposicion(ExposicionVM modelo)
        {
            if (modelo?.oExposicion == null)
            {
                AlertUtil.SetAlert(this, "Error", "Datos inválidos para actualizar la exposición", "error");
                return RedirectToAction(nameof(Conferencia));
            }

            try
            {
                var exposicion = _DBContext.Exposicions.Find(modelo.oExposicion.CodigoExposicion);
                if (exposicion == null)
                {
                    AlertUtil.SetAlert(this, "Error", "No se encontró la exposición", "error");
                    return RedirectToAction(nameof(Conferencia));
                }

                exposicion.IdCongreso = modelo.oExposicion.IdCongreso;
                exposicion.CodigoCongresista = modelo.oExposicion.CodigoCongresista;
                exposicion.NombreExposicion = modelo.oExposicion.NombreExposicion;
                exposicion.FechaExposicion = modelo.oExposicion.FechaExposicion;
                exposicion.SalaExposicion = modelo.oExposicion.SalaExposicion;
                exposicion.EstadoExposicion = modelo.oExposicion.EstadoExposicion;

                _DBContext.SaveChanges();

                AlertUtil.SetAlert(this, "Éxito", "Exposición actualizada correctamente", "success");
                return RedirectToAction(nameof(Conferencia));
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "Error", $"Error al actualizar la exposición: {ex.Message}", "error");

                modelo.ListaExposiciones = _DBContext.Exposicions
                    .Include(e => e.IdCongresoNavigation)
                    .Include(e => e.CodigoCongresistaNavigation)
                    .OrderBy(e => e.NombreExposicion)
                    .ToPagedList(1, 5);

                modelo.ListaCongresos = _DBContext.Congresos.ToList();
                modelo.ListaCongresistas = _DBContext.Congresista.ToList();
                modelo.ListaCarreras = _DBContext.ExposicionCarreras.ToList();

                return View("Conferencia", modelo);
            }
        }

        // delete post
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult EliminarExposicion(int id)
        {
            try
            {
                var exposicion = _DBContext.Exposicions.Find(id);
                if (exposicion == null)
                {
                    AlertUtil.SetAlert(this, "Error", "No se encontró la exposición", "error");
                    return RedirectToAction(nameof(Conferencia));
                }

                _DBContext.Exposicions.Remove(exposicion);
                _DBContext.SaveChanges();

                AlertUtil.SetAlert(this, "Éxito", "Exposición eliminada correctamente", "success");
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "Error", "Error al eliminar la exposición: " + ex.Message, "error");
            }

            return RedirectToAction(nameof(Conferencia));
        }


        //falta vista posible fusion con conferencia
        [HttpGet]
        public IActionResult ConferenciaCarrera()
        {
            return View();
        }

        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Ticket(int? page, int? idCongreso, string busqueda)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Tickets.AsQueryable();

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
                .Where(t => t.IdCongreso == idCongreso)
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

                    AlertUtil.SetAlert(this, "¡Éxito!", "Se asignaron la asistencias de las conferencias asigndas del dia de hoy.", "success", timer:1500);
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
