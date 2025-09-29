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
        public IActionResult Congresista()
        {

            return View();
        }

        //pendiente de vista -> evaluar si es necesario
        [HttpGet]
        public IActionResult Abreviatura()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Congreso()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Conferencia()
        {
            return View();
        }

        //falta vista posible fusion con conferencia
        [HttpGet]
        public IActionResult ConferenciaCarrera()
        {
            return View();
        }

        [HttpGet]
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
