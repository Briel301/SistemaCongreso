using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CongressSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CongressSystem.Utils;
using System.Security.Claims;
using CongressSystem.ViewModels;
using System.Collections.Generic;

namespace CongressSystem.Controllers;

[Authorize]
public class HomeController : Controller
{
    public readonly CongressSystemContext _DBContext;

    public HomeController(CongressSystemContext context)
    {
        _DBContext = context;
    }

    [HttpGet]
    [Authorize(Roles = "1,2,3,4")]
    public async Task<IActionResult> Index()
    {
        var congresoActivo = _DBContext.Congresos
                   .Where(c => c.EstadoCongreso)
                   .OrderByDescending(c => c.FechaInicio)
                   .FirstOrDefault();

        int? idCongreso = congresoActivo?.IdCongreso;

        if (!idCongreso.HasValue)
        {
            return RedirectToAction("Index", "HomePage");
        }

        if (User.IsInRole("1") || User.IsInRole("2"))
        {   

            var congreso = await _DBContext.Congresos.Include(c => c.IdCicloNavigation).FirstOrDefaultAsync(c => c.IdCongreso == idCongreso.Value);

            int cantidadConferencias = await _DBContext.ExposicionCarreras
                .Where(ep => ep.EstadoExpoCarrera == true && ep.CodigoExposicionNavigation.IdCongreso == idCongreso.Value && ep.CodigoExposicionNavigation.EstadoExposicion == true)
                .Select(ep => ep.CodigoExposicion)
                .Distinct()
                .CountAsync();

            int cantidadCongresistas = await _DBContext.ExposicionCarreras
                .Where(ep => ep.EstadoExpoCarrera == true
                             && ep.CodigoExposicionNavigation.IdCongreso == idCongreso.Value
                             && ep.CodigoExposicionNavigation.EstadoExposicion == true
                             && ep.CodigoExposicionNavigation.CodigoCongresistaNavigation.EstadoCongresista == true)
                .Select(ep => ep.CodigoExposicionNavigation.CodigoCongresista)
                .Distinct()
                .CountAsync();

            int cantidadPersonas = await _DBContext.Personas
                .Where(p => p.IdRol != 1 && p.IdRol != 2
                        && p.EstadoPersona == true
                        && p.CodigoTicketNavigation.IdCongreso == idCongreso.Value)
                .CountAsync();

            int ticketsRegistrados = await _DBContext.Tickets
                .Where(t => t.IdCongreso == idCongreso.Value && t.EstadoTicket == true).CountAsync();

            int ticketsPendientes = await _DBContext.Tickets
                .Where(t => t.IdCongreso == idCongreso.Value && t.EstadoTicket == false).CountAsync();

            ticketsRegistrados -= 1;

            var modelo = new DashBoardVM
            {
                ciclo = congreso.IdCicloNavigation.NombreCiclo,
                NombreCongreso = congreso.TituloCongreso,
                LugarCongreso = congreso.LugarCongreso,
                FechaInicio = congreso.FechaInicio,
                FechaFin = congreso.FechaFin,
                LogoCongreso=congreso.LogoCongreso,
                CantidadConferencias = cantidadConferencias,
                CantidadCongresistas = cantidadCongresistas,
                TicketsRegistrados = ticketsRegistrados,
                TicketsPendientes = ticketsPendientes,
                TotalTickets = ticketsRegistrados + ticketsPendientes,
                CantidadPersonas = cantidadPersonas

            };

            return View(modelo);
        }
        else
        {
            var idPersonaClaim = User.FindFirst("idPerson")?.Value;
            int idPersona = int.Parse(idPersonaClaim);

            List<Asistencium> listaAsistencias = _DBContext.Asistencia
                .Include(a => a.CodigoExpoCarreraNavigation)               
                    .ThenInclude(ec => ec.CodigoExposicionNavigation)
                        .ThenInclude(e => e.CodigoCongresistaNavigation)
                            .ThenInclude(a => a.CodigoAbreviaturaNavigation)
                .Where(a => a.CodigoPersona == idPersona
                       && a.CodigoExpoCarreraNavigation.CodigoExposicionNavigation.IdCongreso == idCongreso.Value
                       && a.CodigoExpoCarreraNavigation.CodigoExposicionNavigation.IdCongresoNavigation.EstadoCongreso == true
                       )
                       
                .ToList();

            return View(listaAsistencias);
        }

        
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cometario(int CodigoAsistencia, string Comentario, int Calificacion)
    {
        if (string.IsNullOrWhiteSpace(Comentario) || Calificacion < 1 || Calificacion > 5)
        {
            AlertUtil.SetAlert(this, "!Aviso!", "Debe escribir un comentario y seleccionar una calificación.", "info", true);
            return RedirectToAction("Index", "Home");
        }

        var asistencia = _DBContext.Asistencia.Find(CodigoAsistencia);
        if (asistencia != null)

        {
            asistencia.Comentario = Comentario;
            asistencia.Calificacion = Calificacion;
            asistencia.FechaComentario = DateTime.Now;
            _DBContext.SaveChanges();
        }

        AlertUtil.SetAlert(this, "!Éxito!", "Su comentario ha sido enviado.", "success", timer:1500);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [Authorize(Roles = "1,2,3,4")]
    public IActionResult Perfil()
    {

        var idPersonaClaim = User.FindFirst("idPerson")?.Value;
        int idPersona = int.Parse(idPersonaClaim);
        Persona oPersona = _DBContext.Personas.Find(idPersona);

        if (User.IsInRole("4")){

            //buscar idFcultad por idCarrera
            var carrera = _DBContext.Carreras
                                .FirstOrDefault(c => c.IdCarrera == oPersona.IdCarrera);
            int? idFacultad = carrera?.IdFacultad;

            //Llenado de facultad con seleccion de idFacultad
            ViewBag.Facultades = new SelectList(_DBContext.Facultads, "IdFacultad", "NombreFacultad", idFacultad);


            //llenado de carrera por facultad seleccionda
            if (idFacultad.HasValue)
            {
                ViewBag.Carreras = new SelectList(
                    _DBContext.Carreras.Where(c => c.IdFacultad == idFacultad.Value),"IdCarrera","NombreCarrera", oPersona.IdCarrera);
            }
            else
            {
                ViewBag.Carreras = new SelectList(_DBContext.Carreras, "IdCarrera", "NombreCarrera", oPersona.IdCarrera);
            }

            // llenado de jornadas y seleccion de facultad seleccionada
            var jornadasDeCarrera = _DBContext.Pensums
             .Where(p => p.IdCarrera == oPersona.IdCarrera)
             .Select(p => p.IdJornada)
             .Distinct().ToList();

            var jornadas = _DBContext.Jornada
                .Where(j => jornadasDeCarrera.Contains(j.IdJornada))
                .ToList();

            ViewBag.Jornadas = new SelectList(jornadas, "IdJornada", "NombreJornada", oPersona.IdJornada);
        }

        return View(oPersona);
    }


    [HttpGet]
    public JsonResult GetCarreras(int idFacultad)
    {
        var carreras = _DBContext.Carreras
            .Where(c => c.IdFacultad == idFacultad && c.EstadoCarrera)
            .Select(c => new { c.IdCarrera, c.NombreCarrera }).ToList();
        return Json(carreras);
    }

    [HttpGet]
    public JsonResult GetJornadas(int idCarrera)
    {
        var jornadas = _DBContext.Pensums
            .Where(p => p.IdCarrera == idCarrera && p.IdCarreraNavigation.EstadoCarrera && p.IdJornadaNavigation.EstadoJornada)
            .Select(p => new { p.IdJornada, Nombre = p.IdJornadaNavigation.NombreJornada })
            .Distinct().ToList();
        return Json(jornadas);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Perfil(Persona model)
    {
        try
        {

            if(string.IsNullOrWhiteSpace(model.NombresPersona) || string.IsNullOrWhiteSpace(model.ApellidosPersona) || string.IsNullOrWhiteSpace(model.CorreoPersona)){

                AlertUtil.SetAlert(this, "¡Error!", "Todos los campos obligatorios deben estar llenos.", "error");
                return RedirectToAction("Perfil", "Home");
            }



            var oPersona = _DBContext.Personas.Find(model.CodigoPersona);

            if (oPersona != null)
            {
                oPersona.NombresPersona = model.NombresPersona;
                oPersona.ApellidosPersona = model.ApellidosPersona;
                oPersona.CorreoPersona = model.CorreoPersona; 

                if(User.IsInRole ("4"))
                {
                    if (string.IsNullOrWhiteSpace(model.CarnePersona) || model.IdCarrera == null || model.IdJornada == null)
                    {
                        AlertUtil.SetAlert(this, "¡Cuidado!", "Los campos de carrera y jornada son obligatorios. Inténtelo nuevamente.", "warning", true);


                        return RedirectToAction("Perfil", "Home");
                    }

                    oPersona.CarnePersona = model.CarnePersona;
                    oPersona.IdCarrera = model.IdCarrera;
                    oPersona.IdJornada = model.IdJornada;

                }
                
                _DBContext.SaveChanges();

                var identity = (ClaimsIdentity)User.Identity;

                //actualizcion de los claims
                identity.RemoveClaim(identity.FindFirst("name"));
                identity.AddClaim(new Claim("name", oPersona.NombresPersona));
                identity.RemoveClaim(identity.FindFirst("lastName"));
                identity.AddClaim(new Claim("lastName", oPersona.ApellidosPersona));

                // actualizacion de las cookies
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity)
                );

                AlertUtil.SetAlert(this, "¡Exito!", "Se ha modificado tu perfil", "success");
            }
        }
        catch (Exception ex)
        {
            string mensaje = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {mensaje}", "error");
        }

        return RedirectToAction("Index", "Home");
    }


    public IActionResult Privacy()
    {
        return View();
    }

    public async Task<IActionResult> GoOut()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "Access");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
