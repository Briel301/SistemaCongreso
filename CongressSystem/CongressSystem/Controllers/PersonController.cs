using CongressSystem.Models;
using CongressSystem.Utils;
using CongressSystem.ViewModels;
using CongressSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;
using static CongressSystem.ViewModels.AsignacionCursoVM;


namespace CongressSystem.Controllers
{
    [Authorize]
    public class PersonController : Controller
    {
        private readonly CongressSystemContext _DBContext;
        private readonly EmailService _emailService;

        public PersonController(CongressSystemContext context, EmailService emailService)
        {
            _DBContext = context;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Administradores()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Alumnos(int? page, int? opcion, string busqueda, int? idEditar)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Personas.Where(p => p.IdRol == 4).AsQueryable();

            if(User.IsInRole("2"))
            {
                lista = lista.Where(p => p.EstadoPersona);
            }


            if (!string.IsNullOrEmpty(busqueda))
            {
                if (opcion == 1)
                    lista = lista.Where(p => p.CarnePersona.Contains(busqueda));
                else if (opcion == 2)
                    lista = lista.Where(p => p.NombresPersona.Contains(busqueda));
                else if (opcion == 3)
                    lista = lista.Where(p => p.UsuarioPersona.Contains(busqueda));
            }

            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            ListasPersonasVM.editarPersona alumnoEditar = null;

            if (idEditar.HasValue)
            {
                var alumno = _DBContext.Personas.FirstOrDefault(p => p.CodigoPersona == idEditar.Value);
                if (alumno != null)
                {
                    alumnoEditar = new ListasPersonasVM.editarPersona
                    {
                        CodigoPersona = alumno.CodigoPersona,                       
                        NombresPersona = alumno.NombresPersona,
                        ApellidosPersona = alumno.ApellidosPersona,
                        CorreoPersona = alumno.CorreoPersona
                    };
                }
            }

            var model = new ListasPersonasVM.listaVM
            {
                oPersonas = pagedList,
                edicion = alumnoEditar
            };

            ViewBag.OpcionSeleccionada = opcion;
            ViewBag.Busqueda = busqueda;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditarAlumno(ListasPersonasVM.editarPersona model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var alumno = _DBContext.Personas.FirstOrDefault(p => p.CodigoPersona == model.CodigoPersona);

                    if (alumno != null)
                    {
                        alumno.NombresPersona = model.NombresPersona;
                        alumno.ApellidosPersona = model.ApellidosPersona;
                        alumno.CorreoPersona = model.CorreoPersona;

                        _DBContext.Update(alumno);
                        _DBContext.SaveChanges();

                       
                        AlertUtil.SetAlert(this, "¡Éxito!", "Se ha actualizado la información del alumno.", "success", true);
                    }

                    return RedirectToAction("Alumnos");
                }

                
                var lista = _DBContext.Personas.Where(p => p.IdRol == 4).AsQueryable();

                if (User.IsInRole("2"))
                {
                    lista = lista.Where(p => p.EstadoPersona);
                }

                var pagedList = lista.ToPagedList(1, 10);

                var vm = new ListasPersonasVM.listaVM
                {
                    oPersonas = pagedList,
                    edicion = model
                };

                return View("Alumnos", vm);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                return RedirectToAction("Alumnos");
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RestablecerPassword(int? idPersona)
        {
            if (!idPersona.HasValue)
                return RedirectToAction("Alumnos");

            var alumno = _DBContext.Personas.FirstOrDefault(p => p.CodigoPersona == idPersona.Value);
            if (alumno == null)
            {
                AlertUtil.SetAlert(this, "¡Error!", "No se encontró el alumno.", "error", true);
                return RedirectToAction("Alumnos");
            }

            try
            {
                // Genera la nueva contraseña
                string password = PasswordUtil.generateRandomPassword();
                string passwordHash = PasswordUtil.ConvertSHA3_512(password);

                // Guarda el hash en la BD (exactamente como en registro)
                alumno.PasswordPersona = passwordHash;
                _DBContext.SaveChanges();

                // Envía la contraseña original por correo
                string path = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "Credentials_Template.html");
                string content = System.IO.File.ReadAllText(path);

                string htmlBody = string.Format(content,
                    alumno.NombresPersona,
                    alumno.ApellidosPersona,
                    alumno.UsuarioPersona,
                    password);

                var emailDTO = new EmailDTO
                {
                    To = alumno.CorreoPersona,
                    Subject = "Restablecimiento de credenciales",
                    Body = htmlBody
                };

                bool emailSent = _emailService.Enviar(emailDTO);

                if (emailSent)
                    AlertUtil.SetAlert(this, "¡Exito!", "Se han enviado sus credenciales al correo.", "success", true);
                else
                    AlertUtil.SetAlert(this, "¡Error!", "No se ha logrado enviarle sus credenciales.", "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un problema: {ex.Message}", "error", true);
            }

            return RedirectToAction("Alumnos");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstadoPersona(int? idPersona)
        {
            try
            {
                if (!idPersona.HasValue)
                    return RedirectToAction("Alumnos");

                var alumno = _DBContext.Personas.FirstOrDefault(p => p.CodigoPersona == idPersona.Value);
                if (alumno == null)
                {
                    AlertUtil.SetAlert(this, "¡Error!", "No se encontró el alumno.", "error", true);
                    return RedirectToAction("Alumnos");
                }

                // Alterna el estado
                alumno.EstadoPersona = !alumno.EstadoPersona;
                _DBContext.Update(alumno);
                _DBContext.SaveChanges();

                // Mensaje según el nuevo estado
                string mensaje = alumno.EstadoPersona
                    ? "El alumno ha sido activado."
                    : "El alumno ha sido desactivado.";
                AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Alumnos");
        }


        [HttpGet]
        public IActionResult Catedratico(int? page, int? opcion, string busqueda, int? idEditar)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Personas.Where(p => p.IdRol == 3).AsQueryable();

            if (User.IsInRole("2"))
            {
                lista = lista.Where(p => p.EstadoPersona);
            }


            if (!string.IsNullOrEmpty(busqueda))
            {
                 if (opcion == 1)
                    lista = lista.Where(p => p.NombresPersona.Contains(busqueda));
                else if (opcion == 2)
                    lista = lista.Where(p => p.UsuarioPersona.Contains(busqueda));
            }

            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            ListasPersonasVM.editarPersona catedraticoEditar = null;

            if (idEditar.HasValue)
            {
                var catedratico = _DBContext.Personas.FirstOrDefault(p => p.CodigoPersona == idEditar.Value);
                if (catedratico != null)
                {
                    catedraticoEditar = new ListasPersonasVM.editarPersona
                    {
                        CodigoPersona = catedratico.CodigoPersona,
                        NombresPersona = catedratico.NombresPersona,
                        ApellidosPersona = catedratico.ApellidosPersona,
                        CorreoPersona = catedratico.CorreoPersona
                    };
                }
            }

            var model = new ListasPersonasVM.listaVM
            {
                oPersonas = pagedList,
                edicion = catedraticoEditar
            };

            ViewBag.OpcionSeleccionada = opcion;
            ViewBag.Busqueda = busqueda;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditarCatedratico(ListasPersonasVM.editarPersona model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var catedratico = _DBContext.Personas.FirstOrDefault(p => p.CodigoPersona == model.CodigoPersona);

                    if (catedratico != null)
                    {
                        catedratico.NombresPersona = model.NombresPersona;
                        catedratico.ApellidosPersona = model.ApellidosPersona;
                        catedratico.CorreoPersona = model.CorreoPersona;

                        _DBContext.Update(catedratico);
                        _DBContext.SaveChanges();


                        AlertUtil.SetAlert(this, "¡Éxito!", "Se ha actualizado la información del catedrático.", "success", true);
                    }

                    return RedirectToAction("Catedratico");
                }


                var lista = _DBContext.Personas.Where(p => p.IdRol == 3).AsQueryable();

                if (User.IsInRole("2"))
                {
                    lista = lista.Where(p => p.EstadoPersona);
                }

                var pagedList = lista.ToPagedList(1, 10);

                var vm = new ListasPersonasVM.listaVM
                {
                    oPersonas = pagedList,
                    edicion = model
                };

                return View("Catedratico", vm);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                return RedirectToAction("Catedratico");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RestablecerPasswordCate(int? idPersona)
        {
            if (!idPersona.HasValue)
                return RedirectToAction("Catedratico");

            var catedratico = _DBContext.Personas.FirstOrDefault(p => p.CodigoPersona == idPersona.Value);
            if (catedratico == null)
            {
                AlertUtil.SetAlert(this, "¡Error!", "No se encontró el catedrático.", "error", true);
                return RedirectToAction("Catedratico");
            }

            string password = PasswordUtil.generateRandomPassword();
            catedratico.PasswordPersona = PasswordUtil.ConvertSHA3_512(password);
            _DBContext.Update(catedratico);
            _DBContext.SaveChanges();

            try
            {
                string path = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "Credentials_Template.html");
                string content = System.IO.File.ReadAllText(path);

                string htmlBody = string.Format(content, catedratico.NombresPersona, catedratico.ApellidosPersona, catedratico.UsuarioPersona, password);

                var emailDTO = new EmailDTO
                {
                    To = catedratico.CorreoPersona,
                    Subject = "Restablecimiento de credenciales",
                    Body = htmlBody
                };

                bool emailSent = _emailService.Enviar(emailDTO);

                if (emailSent)
                    AlertUtil.SetAlert(this, "¡Exito!", "Se han enviado las credenciales al correo.", "success", true);
                else
                    AlertUtil.SetAlert(this, "¡Error!", "No se ha logrado enviarle sus credenciales.", "error", true);
            }
            catch
            {
                AlertUtil.SetAlert(this, "¡Error!", "Ocurrió un problema al generar el correo.", "error", true);
            }

            return RedirectToAction("Catedratico");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstadoCate(int? idPersona)
        {
            try
            {
                if (!idPersona.HasValue)
                    return RedirectToAction("Catedratico");

                var catedratico = _DBContext.Personas.FirstOrDefault(p => p.CodigoPersona == idPersona.Value);
                if (catedratico == null)
                {
                    AlertUtil.SetAlert(this, "¡Error!", "No se encontró el catedrático.", "error", true);
                    return RedirectToAction("Catedratico");
                }

                // Alterna el estado
                catedratico.EstadoPersona = !catedratico.EstadoPersona;
                _DBContext.Update(catedratico);
                _DBContext.SaveChanges();

                // Mensaje según el nuevo estado
                string mensaje = catedratico.EstadoPersona
                    ? "El catedrático ha sido activado."
                    : "El catedrático ha sido desactivado.";
                AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Catedratico");
        }

    }
}
