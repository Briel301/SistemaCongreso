using Microsoft.AspNetCore.Mvc;

using CongressSystem.Models;
using CongressSystem.Utils;
using CongressSystem.ViewModels;
using CongressSystem.Services;


using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using System;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace CongressSystem.Controllers
{
    public class AccessController : Controller
    {

        private readonly CongressSystemContext _DBContext;
        private readonly EmailService _emailService;

        public AccessController(CongressSystemContext context, EmailService emailService)
        {
            _DBContext = context;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            ViewData["Message"] = null;
            if (User.Identity!.IsAuthenticated) return RedirectToAction("Index", "Home");
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM model)
        {

            var accountFound = await _DBContext.Personas
                .Include(r => r.IdRolNavigation)
                .Where(c => c.UsuarioPersona == model.Usuario && c.EstadoPersona == true)
                .FirstOrDefaultAsync();

            if (accountFound == null)
            {
                ViewData["Message"] = "Credenciales incorrectas";
                return View(model);
            }

            string hashIngresado = PasswordUtil.ConvertSHA3_512(model.Password.Trim());

            if (hashIngresado != accountFound.PasswordPersona)
            {
                ViewData["Message"] = "Credenciales incorrectas";
                return View(model);
            }


            List<Claim> claims = new List<Claim>()
            {
                new Claim("idPerson", accountFound.CodigoPersona.ToString()),
                new Claim("name", accountFound.NombresPersona.ToString()),
                new Claim("lastName", accountFound.ApellidosPersona.ToString()),
                new Claim(ClaimTypes.Role, accountFound.IdRol.ToString()),
                new Claim("rolName", accountFound.IdRolNavigation.NombreRol)
            };

            ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            AuthenticationProperties properties = new AuthenticationProperties()
            {
                AllowRefresh = true
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                properties
            );

            return RedirectToAction("Index", "Home");
        }


        [HttpGet]
        public IActionResult Authentication()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Authentication(AuthenticationVM model)
        {
            var ticketFound = await _DBContext.Tickets      
                .Where(t => t.Ticket1 == model.Ticket && t.EstadoTicket == false)
                .FirstOrDefaultAsync();

            if (ticketFound == null)
            {
                ViewData["Message"] = "Número de ticket no válido o ya registrado";
                return View(model);
            }

            HttpContext.Session.SetString("CodigoValido", "true");
            HttpContext.Session.SetString("TicketIngresado", ticketFound.Ticket1);

            return RedirectToAction("Record", "Access");
        }

        [HttpGet]
        public IActionResult Record()
        {
            var codigoValido = HttpContext.Session.GetString("CodigoValido");
            if (codigoValido != "true")
                return RedirectToAction("Authentication", "Access");

            HttpContext.Session.Remove("CodigoValido");

            var facultades = _DBContext.Facultads.Where(f => f.EstadoFacultad == true).ToList();
            ViewBag.Facultades = new SelectList(facultades, "IdFacultad", "NombreFacultad");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Record(Persona model)
        {
            try
            {
                var ticket = HttpContext.Session.GetString("TicketIngresado");

                if (string.IsNullOrEmpty(ticket))
                {
                    TempData["Message"] = "¡Ocurrió un error intente de nuevo!";
                    return RedirectToAction("Authentication", "Access");
                }

                var ticketEntity = await _DBContext.Tickets
                    .Where(t => t.Ticket1 == ticket && t.EstadoTicket == false)
                    .FirstOrDefaultAsync();

                if (ticketEntity == null)
                {
                    ViewData["Error"] = "El código de ticket no es válido o ya fue registrado.";
                    return View(model);
                }

                string password = PasswordUtil.generateRandomPassword();
                string passwordHash = PasswordUtil.ConvertSHA3_512(password);
                model.PasswordPersona = passwordHash;
                model.IdRol = 4;
                model.CodigoTicket = ticketEntity.CodigoTicket;
                model.UsuarioPersona = ticketEntity.Ticket1;
                model.EstadoPersona = true;

                ticketEntity.EstadoTicket = true;

                _DBContext.Personas.Add(model);
                await _DBContext.SaveChangesAsync();

                HttpContext.Session.Remove("TicketIngresado");

                // Enviar correo
                string path = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "Credentials_Template.html");
                string content = System.IO.File.ReadAllText(path);

                string htmlBody = string.Format(content, model.NombresPersona, model.ApellidosPersona, model.UsuarioPersona, password);

                var emailDTO = new EmailDTO
                {
                    To = model.CorreoPersona,
                    Subject = "Credenciales de acceso",
                    Body = htmlBody
                };

                bool emailSent = _emailService.Enviar(emailDTO);

                if (emailSent)
                {
                    TempData["Mensaje"] = "Hemos enviado un correo con sus credenciales al correo proporcionado, revise su bandeja de entrada o su carpeta spam.";
                    TempData["TipoAlerta"] = "alert-success";
                }
                else
                {
                    TempData["Mensaje"] = "No se pudo enviar el correo. Inténtelo más tarde.";
                    TempData["TipoAlerta"] = "alert-danger";
                }

                return RedirectToAction("Login", "Access");
            }
            catch
            {
                ViewData["Message"] = "¡Ocurrió un error intenta más tarde!";
                return View(model);
            }
        }






    }
}
