using Microsoft.AspNetCore.Mvc;

using CongressSystem.Models;
using CongressSystem.Utils;
using CongressSystem.ViewModels;
using CongressSystem.Services;

using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Hosting;


namespace CongressSystem.Controllers
{
    public class AccessController : Controller
    {

        private readonly CongressSystemContext _DBContext;
        private readonly EmailService _emailService;
        private readonly IWebHostEnvironment _env;

        public AccessController(CongressSystemContext context, EmailService emailService, IWebHostEnvironment env)
        {
            _DBContext = context;
            _emailService = emailService;
            _env = env;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity!.IsAuthenticated) return RedirectToAction("Index", "Home");
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM model)
        {

            var accountFound = await _DBContext.Personas
                .Include(r => r.IdRolNavigation)
                .Where(c => c.UsuarioPersona == model.Usuario && c.EstadoPersona)
                .FirstOrDefaultAsync();

            if (accountFound == null)
            {
                AlertUtil.SetAlert(this, "Error", "Credenciales incorrectas", "error");
                return View(model);
            }

            string hashIngresado = PasswordUtil.ConvertSHA3_512(model.Password.Trim());

            if (hashIngresado != accountFound.PasswordPersona)
            {
                AlertUtil.SetAlert(this, "Error", "Credenciales incorrectas", "error");
                return View(model);
            }


            List<Claim> claims = new List<Claim>()
            {
                new Claim("idPerson", accountFound.CodigoPersona.ToString()),
                new Claim("name", accountFound.NombresPersona.ToString()),
                new Claim("lastName", accountFound.ApellidosPersona.ToString()),
                new Claim(ClaimTypes.Role, accountFound.IdRol.ToString()),
                new Claim("rolName", accountFound.IdRolNavigation.NombreRol),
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

            
            AlertUtil.SetAlert(this,"¡Bienvenido!","Bienvenido al sistema de Congresos Udeo","success",timer:1500);

            if (accountFound.IdRol == 4)
            {
                return RedirectToAction("InformacionGeneral", "Alumno");
            }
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

            AlertUtil.SetAlert(this, "¡Exito!", "Número de ticket valido", "success", timer:1500);
            return RedirectToAction("Record", "Access");
        }

        [HttpGet]
        public IActionResult Record()
        {
            var codigoValido = HttpContext.Session.GetString("CodigoValido");
            if (codigoValido != "true")
                return RedirectToAction("Authentication", "Access");

            HttpContext.Session.Remove("CodigoValido");

            var facultades = _DBContext.Facultads.Where(f => f.EstadoFacultad).ToList();
            ViewBag.Facultades = new SelectList(facultades, "IdFacultad", "NombreFacultad");

            return View();
        }

        [HttpGet]
        public JsonResult GetCarreras(int facultadId)
        {
            var carreras = _DBContext.Carreras
                            .Where(c => c.IdFacultad == facultadId)
                            .Select(c => new { c.IdCarrera, c.NombreCarrera })
                            .ToList();

            return Json(carreras);
        }


        [HttpGet]
        public JsonResult GetJornadas(int carreraId)
        {
            var jornadas = _DBContext.Pensums
                            .Where(c => c.IdCarrera == carreraId)
                            .Select(c => new { c.IdJornada, c.IdJornadaNavigation.NombreJornada })
                            .Distinct()
                            .ToList();

            return Json(jornadas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Record(RecordVM model)
        {
            try
            {
                if (model.IdCarrera != null || model.IdJornada != null)
                {
                    var ticket = HttpContext.Session.GetString("TicketIngresado");

                    if (string.IsNullOrEmpty(ticket))
                    {
                        AlertUtil.SetAlert(this, "¡Aviso!", "Número de ticket no válido o ya registrado", "warning");
                        return RedirectToAction("Authentication", "Access");
                    }

                    var ticketEntity = await _DBContext.Tickets
                        .Where(t => t.Ticket1 == ticket && !t.EstadoTicket && t.IdCongresoNavigation.EstadoCongreso)
                        .FirstOrDefaultAsync();

                    if (ticketEntity == null)
                    {
                        AlertUtil.SetAlert(this, "¡Aviso!", "Número de ticket no válido o ya registrado", "warning");
                        return RedirectToAction("Authentication", "Access");
                    }

                    string password = PasswordUtil.generateRandomPassword();
                    string passwordHash = PasswordUtil.ConvertSHA3_512(password);

                    var persona = new Persona
                    {
                        CarnePersona = model.CarnePersona,
                        CorreoPersona = model.CorreoPersona,
                        NombresPersona = model.NombresPersona,
                        ApellidosPersona = model.ApellidosPersona,
                        IdCarrera = model.IdCarrera,
                        IdJornada = model.IdJornada,
                        IdRol = 4,
                        CodigoTicket = ticketEntity.CodigoTicket,
                        UsuarioPersona = ticketEntity.Ticket1,
                        PasswordPersona = passwordHash,
                        EstadoPersona = true
                    };

                    ticketEntity.EstadoTicket = true;
                    ticketEntity.FechaRegistro = DateTime.Now;

                    _DBContext.Personas.Add(persona);
                    await _DBContext.SaveChangesAsync();

                    HttpContext.Session.Remove("TicketIngresado");

                    // Determinar facultad (Ciencias Económicas vs Ingeniería)
                    int? facultadId = model.IdFacultad;
                    if (!facultadId.HasValue && model.IdCarrera.HasValue)
                    {
                        facultadId = await _DBContext.Carreras
                            .Where(c => c.IdCarrera == model.IdCarrera.Value)
                            .Select(c => (int?)c.IdFacultad)
                            .FirstOrDefaultAsync();
                    }

                    string templateFileName = "Credentials_Template.html";
                    string emailSubject = "Credenciales de acceso";
                    Dictionary<string, string>? linkedResources = null;
                    string imagesDir = Path.Combine(_env.WebRootPath, "EmailTemplates", "images");

                    if (facultadId == 2) // Ciencias Económicas
                    {
                        templateFileName = "Credentials_Template_Economicas.html";
                        emailSubject = "Credenciales de acceso - Ciencias Económicas";
                        linkedResources = new Dictionary<string, string>
                        {
                            { "header_img", Path.Combine(imagesDir, "economicas_header.png") },
                            { "footer_img", Path.Combine(imagesDir, "economicas_footer.png") }
                        };
                    }
                    else if (facultadId == 1) // Ingeniería
                    {
                        templateFileName = "Credentials_Template_Ingenieria.html";
                        emailSubject = "Credenciales de acceso - Ingeniería";
                        linkedResources = new Dictionary<string, string>
                        {
                            { "header_img", Path.Combine(imagesDir, "ingenieria_header.png") },
                            { "footer_img", Path.Combine(imagesDir, "ingenieria_footer.png") }
                        };
                    }

                    // Ruta segura en wwwroot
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
                        Subject = emailSubject,
                        Body = htmlBody,
                        LinkedResources = linkedResources
                    };

                    bool emailSent = _emailService.Enviar(emailDTO);

                    if (emailSent)
                        AlertUtil.SetAlert(this, "¡Éxito!", "Se han enviado sus credenciales al correo proporcionado.", "success", true);
                    else
                        AlertUtil.SetAlert(this, "¡Error!", "No se logró enviar las credenciales. Contacte al administrador.", "error", true);

                    return RedirectToAction("Login", "Access");

                }
                else
                {
                    return RedirectToAction("Authentication", "Access");
                }

                
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                return View(model);
            }
        }




    }
}
