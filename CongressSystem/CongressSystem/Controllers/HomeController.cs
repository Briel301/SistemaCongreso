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

namespace CongressSystem.Controllers;

[Authorize]
public class HomeController : Controller
{
    public readonly CongressSystemContext _DBContext;

    public HomeController(CongressSystemContext context)
    {
        _DBContext = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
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
            var oPersona = _DBContext.Personas.Find(model.CodigoPersona);

            if (oPersona != null)
            {
                oPersona.NombresPersona = model.NombresPersona;
                oPersona.ApellidosPersona = model.ApellidosPersona;
                oPersona.CorreoPersona = model.CorreoPersona; 

                if(User.IsInRole ("4"))
                {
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
