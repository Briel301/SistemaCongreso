using CongressSystem.Models;
using CongressSystem.Utils;
using CongressSystem.ViewModels;
using CongressSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Hosting;
using System.Collections.Generic;

namespace CongressSystem.Controllers
{
    [Authorize]
    public class PersonController : Controller
    {
        private readonly CongressSystemContext _DBContext;
        private readonly EmailService _emailService; 
        private readonly IWebHostEnvironment _env;

        public PersonController(CongressSystemContext context, EmailService emailService, IWebHostEnvironment env)
        {
            _DBContext = context;
            _emailService = emailService; 
            _env = env;
        }

        public IActionResult EditarPersona(ListasPersonasVM.editarPersona model, string vista, string personMenssege)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var persona = _DBContext.Personas.FirstOrDefault(p => p.CodigoPersona == model.CodigoPersona);

                    if (persona != null)
                    {
                        persona.NombresPersona = model.NombresPersona;
                        persona.ApellidosPersona = model.ApellidosPersona;
                        persona.CorreoPersona = model.CorreoPersona;

                        _DBContext.Personas.Update(persona);
                        _DBContext.SaveChanges();


                        AlertUtil.SetAlert(this, "¡Éxito!", $"Se ha actualizado la información del {personMenssege}.", "success", true);
                    }

                    return RedirectToAction(vista);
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

                return View(vista, vm);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                return RedirectToAction(vista);
            }
        }

        public IActionResult CambioEstado(int? idPersona, string vista, string personMenssege)
        {
            try
            {
                if (!idPersona.HasValue)
                    return RedirectToAction(vista);

                var persona = _DBContext.Personas.FirstOrDefault(p => p.CodigoPersona == idPersona.Value);
                if (persona == null)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"No se encontró el {personMenssege}.", "error", true);
                    return RedirectToAction(vista);
                }

                // Alterna el estado
                persona.EstadoPersona = !persona.EstadoPersona;
                _DBContext.Update(persona);
                _DBContext.SaveChanges();

                // Mensaje según el nuevo estado
                string mensaje = persona.EstadoPersona
                    ? $"El {personMenssege} ha sido activado."
                    : $"El {personMenssege} ha sido desactivado.";
                AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction(vista);
        }

        public IActionResult RestablecerPassword(int? idPersona, string vista, string personMenssege)
        {
            if (!idPersona.HasValue)
                return RedirectToAction(vista);

            var persona = _DBContext.Personas.FirstOrDefault(p => p.CodigoPersona == idPersona.Value);
            if (persona == null)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"No se encontró el {personMenssege}.", "error", true);
                return RedirectToAction(vista);
            }

            try
            {
                string password = PasswordUtil.generateRandomPassword();
                string passwordHash = PasswordUtil.ConvertSHA3_512(password);

                persona.PasswordPersona = passwordHash;
                _DBContext.SaveChanges();

                int? facultadId = null;
                if (persona.IdCarrera.HasValue)
                {
                    facultadId = _DBContext.Carreras
                        .Where(c => c.IdCarrera == persona.IdCarrera.Value)
                        .Select(c => (int?)c.IdFacultad)
                        .FirstOrDefault();
                }

                string templateFileName = "Credentials_Template.html";
                string emailSubject = "Restablecimiento de credenciales";
                Dictionary<string, string>? linkedResources = null;
                string imagesDir = Path.Combine(_env.WebRootPath, "EmailTemplates", "images");

                if (persona.IdRol == 3) // Catedrático
                {
                    templateFileName = "Credentials_Template_Catedraticos.html";
                    emailSubject = "Restablecimiento de credenciales - Catedrático";
                    linkedResources = new Dictionary<string, string>
                    {
                        { "header_img", Path.Combine(imagesDir, "profesores_header.png") },
                        { "footer_img", Path.Combine(imagesDir, "profesores_footer.png") }
                    };
                }
                else if (facultadId == 2) // Ciencias Económicas
                {
                    templateFileName = "Credentials_Template_Economicas.html";
                    emailSubject = "Restablecimiento de credenciales - Ciencias Económicas";
                    linkedResources = new Dictionary<string, string>
                    {
                        { "header_img", Path.Combine(imagesDir, "economicas_header.png") },
                        { "footer_img", Path.Combine(imagesDir, "economicas_footer.png") }
                    };
                }
                else if (facultadId == 1) // Ingeniería
                {
                    templateFileName = "Credentials_Template_Ingenieria.html";
                    emailSubject = "Restablecimiento de credenciales - Ingeniería";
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
                    AlertUtil.SetAlert(this, "¡Error!", $"No se encontró la plantilla de correo en: {path}", "error", true);
                    return RedirectToAction(vista);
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
                    AlertUtil.SetAlert(this, "¡Éxito!", "Se han enviado sus credenciales al correo.", "success", true);
                else
                    AlertUtil.SetAlert(this, "¡Error!", "No se logró enviar las credenciales.", "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un problema: {ex.Message}", "error", true);
            }

            return RedirectToAction(vista);
        }




        public IActionResult EliminarPersona(int? idPersona, string vista, string personMenssege)
        {
            try
            {
                if (!idPersona.HasValue)
                    return RedirectToAction(vista);

                var persona = _DBContext.Personas.FirstOrDefault(p => p.CodigoPersona == idPersona.Value);
                if (persona == null)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"No se encontró el {personMenssege}.", "error", true);
                    return RedirectToAction(vista);
                }

                // eliminar de de la BD
                _DBContext.Personas.Remove(persona);
                _DBContext.SaveChanges();

                AlertUtil.SetAlert(this, "¡Éxito!", $"Se ha eliminado de forma definitiva el {personMenssege} de la Base de Datos.", "success", true);
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {   
                AlertUtil.SetAlert(this, "¡Error!", $"No se puede eliminar el {personMenssege} porque está relacionado con otros registros.", "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction(vista);
        }

        [HttpGet]
        [Authorize(Roles = "1")]
        public IActionResult Administradores(int? page, int? opcion, string busqueda, int? idAdmin)
        {
         
            ViewBag.Roles = _DBContext.Rols.Where(r => r.IdRol < 3)
                .Select(r => new SelectListItem { Value = r.IdRol.ToString(), Text = r.NombreRol })
                .ToList();

            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Personas.Include(p => p.IdRolNavigation)
                        .Where(p => p.IdRol == 1 || p.IdRol == 2)
                        .AsQueryable();

            if (!string.IsNullOrEmpty(busqueda))
            {
                if (opcion == 1)
                    lista = lista.Where(p => p.NombresPersona.Contains(busqueda));
                else if (opcion == 2)
                    lista = lista.Where(p => p.ApellidosPersona.Contains(busqueda));
            }

            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            AdminsVM.accionAdmin oAdmin = null;

            if (idAdmin.HasValue)
            {
                if (idAdmin != 0)
                {
                    var admin = _DBContext.Personas.FirstOrDefault(p => p.CodigoPersona == idAdmin.Value);
                    if (admin != null)
                    {
                        oAdmin = new AdminsVM.accionAdmin
                        {
                            CodigoAdmin = admin.CodigoPersona,
                            NombresAdmin = admin.NombresPersona,
                            ApellidosAdmin = admin.ApellidosPersona,
                            CorreoAdmin = admin.CorreoPersona,
                            IdRol = admin.IdRol
                        };
                    }
                }
                else
                {
                    oAdmin = new AdminsVM.accionAdmin(); 
                }
            }

            var model = new AdminsVM.listaVM
            {
                oPersonas = pagedList,
                accion = oAdmin
            };

            ViewBag.OpcionSeleccionada = opcion;
            ViewBag.Busqueda = busqueda;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult AccionAdmin(AdminsVM.accionAdmin model)
        {
            if (!ModelState.IsValid)
            {
                // recragar lista de paginacion
                var lista = _DBContext.Personas.Include(p => p.IdRolNavigation)
                            .Where(p => p.IdRol == 1 || p.IdRol == 2);
                var pagedList = lista.ToPagedList(1, 10);

                var vm = new AdminsVM.listaVM
                {
                    oPersonas = pagedList,
                    accion = model
                };

               ViewBag.Roles = _DBContext.Rols.Where(r => r.IdRol < 3)
                    .Select(r => new SelectListItem { Value = r.IdRol.ToString(), Text = r.NombreRol })
                    .ToList();


                return View("Administradores", vm);
            }

            if (model.CodigoAdmin == 0)
            {

                try
                {
                    string password = PasswordUtil.generateRandomPassword();
                    string passwordHash = PasswordUtil.ConvertSHA3_512(password);

                    var nombres = (model.NombresAdmin ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    var apellidos = (model.ApellidosAdmin ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    string usuario = $"{nombres.FirstOrDefault() ?? ""}.{apellidos.FirstOrDefault() ?? ""}".ToLower();


                    var nuevoAdmin = new Persona
                    {
                        IdRol = model.IdRol,
                        CodigoTicket = 0,
                        NombresPersona = model.NombresAdmin,
                        ApellidosPersona = model.ApellidosAdmin,
                        UsuarioPersona = usuario,
                        PasswordPersona = passwordHash,
                        CorreoPersona = model.CorreoAdmin,
                        EstadoPersona = true,
                    };
                    _DBContext.Personas.Add(nuevoAdmin);
                    _DBContext.SaveChanges();

                    // enviar correo
                    string path = Path.Combine(_env.WebRootPath, "EmailTemplates", "Credentials_Template.html");

                    if (!System.IO.File.Exists(path))
                    {
                        AlertUtil.SetAlert(this, "¡Error!", $"No se encontró la plantilla de correo en: {path}", "error", true);
                        return RedirectToAction("Administradores");
                    }
                    string content = System.IO.File.ReadAllText(path);

                    string htmlBody = string.Format(content,
                        nuevoAdmin.NombresPersona,
                        nuevoAdmin.ApellidosPersona,
                        nuevoAdmin.UsuarioPersona,
                        password);

                    var emailDTO = new EmailDTO
                    {
                        To = nuevoAdmin.CorreoPersona,
                        Subject = "Envio de credenciales",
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
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }

            }
            else
            {
                try
                {
                    // editar administrador existente
                    var admin = _DBContext.Personas.FirstOrDefault(p => p.CodigoPersona == model.CodigoAdmin);
                    if (admin != null)
                    {
                        admin.NombresPersona = model.NombresAdmin;
                        admin.ApellidosPersona = model.ApellidosAdmin;
                        admin.CorreoPersona = model.CorreoAdmin;
                        admin.IdRol = model.IdRol;

                        _DBContext.Update(admin);
                        _DBContext.SaveChanges();

                        AlertUtil.SetAlert(this, "¡Exito!", "Se han editado el administrador.", "success", true);
                    }
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }
            }

            return RedirectToAction("Administradores");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult CambioEstadoAdmin(int? idAdmin)
        {
            return CambioEstado(idAdmin, "Administradores", "administrador");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult RestablecerPasswordAdmin(int? idAdmin)
        {
            return RestablecerPassword(idAdmin, "Administradores", "administrador");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult EliminarAdmin(int? idAdmin)
        {
            return EliminarPersona(idAdmin, "Administradores", "administrador");
        }

        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Alumnos(int? page, int? opcion, string busqueda, int? idEditar)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Personas.Where(p => p.IdRol == 4).AsQueryable();

            if (User.IsInRole("2"))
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
        [Authorize(Roles = "1,2")]
        public IActionResult EditarAlumno(ListasPersonasVM.editarPersona model)
        {
            return EditarPersona(model, "Alumnos", "alumno");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult RestablecerPasswordAlumno(int? idPersona)
        {
            return RestablecerPassword(idPersona, "Alumnos", "alumno");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult CambiarEstadoAlumno(int? idAlumno)
        {
            return CambioEstado(idAlumno, "Alumnos", "alumno");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult EliminarAlumno(int? idAlumno)
        {
            return EliminarPersona(idAlumno, "Alumnos", "alumno");
        }

        [HttpGet]
        [Authorize(Roles = "1,2")]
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
        [Authorize(Roles = "1,2")]
        public IActionResult EditarCatedratico(ListasPersonasVM.editarPersona model)
        {
            return EditarPersona(model, "Catedratico", "catedrático");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public IActionResult CambiarEstadoCate(int? idCatedratico)
        {
            return CambioEstado(idCatedratico, "Catedratico", "catedrático");
        }     

        [HttpPost]
        [Authorize(Roles = "1,2")]
        [ValidateAntiForgeryToken]
        public IActionResult RestablecerPasswordCate(int? idPersona)
        {
            return RestablecerPassword(idPersona, "Catedratico", "catedrático");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public IActionResult EliminarCate(int? idCatedratico)
        {
            return EliminarPersona(idCatedratico, "Catedratico", "catedrático");
        }
    }
}
