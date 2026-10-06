using CongressSystem.Models;
using CongressSystem.Services;
using CongressSystem.Utils;
using CongressSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CongressSystem.Controllers
{
    public class CatedraticoAccessController : Controller
    {
        private readonly CongressSystemContext _DBContext;
        private readonly EmailService _emailService;
        private readonly IWebHostEnvironment _env;

        public CatedraticoAccessController(CongressSystemContext context, EmailService emailService, IWebHostEnvironment env)
        {
            _DBContext = context;
            _emailService = emailService;
            _env = env;
        }

        [HttpGet]
        public IActionResult AuthenticationCatedratico()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AuthenticationCatedratico(AuthenticationVM model)
        {
            var ticketFound = await _DBContext.Tickets
                .Include(t => t.IdCongresoNavigation)
                .Where(t => t.Ticket1 == model.Ticket
                    && !t.EstadoTicket
                    && t.IdCongresoNavigation.EstadoCongreso)
                .FirstOrDefaultAsync();

            if (ticketFound == null)
            {
                AlertUtil.SetAlert(this, "¡Aviso!", "Número de ticket no valido o ya registrado", "warning");
                return View(model);
            }

            HttpContext.Session.SetString("CodigoValido", "true");
            HttpContext.Session.SetString("TicketIngresado", ticketFound.Ticket1);

            AlertUtil.SetAlert(this, "¡Exito!", "Número de ticket valido", "success", timer: 1500);
            return RedirectToAction("RecordCatedratico", "CatedraticoAccess");
        }


        [HttpGet]
        public IActionResult RecordCatedratico()
        {
            var codigoValido = HttpContext.Session.GetString("CodigoValido");
            if (codigoValido != "true")
                return RedirectToAction("AuthenticationCatedratico", "CatedraticoAccess");

            HttpContext.Session.Remove("CodigoValido");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecordCatedratico(CatedraticoRecord model)
        {
            try
            {
                var ticket = HttpContext.Session.GetString("TicketIngresado");

                if (string.IsNullOrEmpty(ticket))
                {
                    AlertUtil.SetAlert(this, "¡Aviso!", "Numero de ticket no valido o ya registrado", "warning");
                    return RedirectToAction("AuthenticationCatedratico", "CatedraticoAccess");
                }

                var ticketEntity = await _DBContext.Tickets
                     .Where(t => t.Ticket1 == ticket && !t.EstadoTicket && t.IdCongresoNavigation.EstadoCongreso)
                     .FirstOrDefaultAsync();

                if (ticketEntity == null)
                {
                    AlertUtil.SetAlert(this, "¡Aviso!", "Numero de ticket no valido o ya registrado", "warning");
                    return RedirectToAction("AuthenticationCatedratico", "CatedraticoAccess");
                }

                string password = PasswordUtil.generateRandomPassword();
                string passwordHash = PasswordUtil.ConvertSHA3_512(password);

                var persona = new Persona
                {
                    CorreoPersona = model.CorreoPersona,
                    NombresPersona = model.NombresPersona,
                    ApellidosPersona = model.ApellidosPersona,
                    IdRol = 3,
                    CodigoTicket = ticketEntity.CodigoTicket,
                    UsuarioPersona = ticketEntity.Ticket1,
                    PasswordPersona = passwordHash,
                    EstadoPersona = true
                };

                //Actualizacion datos del ticket fechaVenta = fechaRegistro
                ticketEntity.EstadoTicket = true;
                ticketEntity.FechaRegistro = DateTime.Now;

                _DBContext.Personas.Add(persona);
                await _DBContext.SaveChangesAsync();

                HttpContext.Session.Remove("TicketIngresado");

                // Ruta de plantilla e imágenes para Catedráticos
                string imagesDir = Path.Combine(_env.WebRootPath, "EmailTemplates", "images");
                string templateFileName = "Credentials_Template_Catedraticos.html";
                var linkedResources = new Dictionary<string, string>
                {
                    { "header_img", Path.Combine(imagesDir, "profesores_header.png") },
                    { "footer_img", Path.Combine(imagesDir, "profesores_footer.png") }
                };

                string path = Path.Combine(_env.WebRootPath, "EmailTemplates", templateFileName);

                if (!System.IO.File.Exists(path))
                {
                    path = Path.Combine(_env.WebRootPath, "EmailTemplates", "Credentials_Template.html");
                    linkedResources = null;
                }

                if (!System.IO.File.Exists(path))
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"No se encontró la plantilla de correo en: {path}", "error");
                    return View(model);
                }

                string content = System.IO.File.ReadAllText(path);
                string htmlBody = string.Format(content,
                    persona.NombresPersona,
                    persona.ApellidosPersona,
                    persona.UsuarioPersona,
                    password);

                var emailDTO = new EmailDTO
                {
                    To = persona.CorreoPersona,
                    Subject = "Credenciales de acceso - Catedrático",
                    Body = htmlBody,
                    LinkedResources = linkedResources
                };

                bool emailSent = _emailService.Enviar(emailDTO);

                if (emailSent)
                {
                    AlertUtil.SetAlert(this, "¡Exito!", "Se ha enviado sus credenciales al correo proporcionado. Por favor, revise su bandeja de entrada o la carpeta de spam.", "success", true);
                }
                else
                {
                    AlertUtil.SetAlert(this, "¡Error!", "No se ha logrado enviarle sus credenciales, porfavor contactenos.", "error", true);
                }

                return RedirectToAction("Login", "Access");
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                return View(model);
            }

        }


    }
}
