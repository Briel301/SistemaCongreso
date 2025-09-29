using CongressSystem.Models;
using CongressSystem.Services;
using CongressSystem.Utils;
using CongressSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace CongressSystem.Controllers
{
    [Authorize]
    public class AcademicController : Controller
    {

        private readonly CongressSystemContext _DBContext;

        public AcademicController(CongressSystemContext context)
        {
            _DBContext = context;
        }

        [HttpGet]
        public IActionResult Ciclo()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Facultad()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Carrera()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Curso()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Semestre()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Jornada(int? page, int? opcion, string busqueda, int? idJornada)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Jornada.AsQueryable();

            if (User.IsInRole("2"))         
                 lista = lista.Where(j => j.EstadoJornada).AsQueryable();
            
            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            JornadaVM.AccionJornada eJornada = null;

            if (idJornada.HasValue)
            {
                if (idJornada != 0)
                {
                    var jornada = _DBContext.Jornada.FirstOrDefault(j => j.IdJornada == idJornada.Value);

                    if (jornada != null)
                    {
                        eJornada = new JornadaVM.AccionJornada
                        {
                            IdJornada = jornada.IdJornada,
                            NombreJornada = jornada.NombreJornada,     
                        };
                    }
                }
                else
                {
                    eJornada = new JornadaVM.AccionJornada();
                }
            }

            var model = new JornadaVM.listaVM
            {
                oJornada = pagedList,
                Accion = eJornada
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AccionJornada(JornadaVM.AccionJornada model)
        {

            if (!ModelState.IsValid)
            {
                var lista = _DBContext.Jornada.AsQueryable();

                if (User.IsInRole("2"))
                {
                    lista = lista.Where(j => j.EstadoJornada).AsQueryable();
                }

                var pagedList = lista.ToPagedList(1, 10);

                var vm = new JornadaVM.listaVM
                {
                    oJornada = pagedList,
                    Accion = model
                };
                return View("Jornada", vm);
            }

            if(model.IdJornada == 0)//Guardar
            {
                try
                {
                    var nuevaJornada = new Jornadum
                    {
                        NombreJornada = model.NombreJornada,
                        EstadoJornada = true
                    };

                    _DBContext.Add(nuevaJornada);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Exito!", "Se a creado una nueva jornada", "success");
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }

            }
            else //Editar
            {

                try
                {
                    var jornadaEncontrada = _DBContext.Jornada.FirstOrDefault(j => j.IdJornada == model.IdJornada);

                    if (jornadaEncontrada != null)
                    {
                        jornadaEncontrada.NombreJornada = model.NombreJornada;
                        _DBContext.Jornada.Update(jornadaEncontrada);
                        _DBContext.SaveChanges();

                        AlertUtil.SetAlert(this, "¡Exito!", "Se a editado una jornada", "success");
                    }
                }
                catch (Exception ex)
                {
                    AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
                }
            }

                return RedirectToAction("Jornada");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambioEstadoJornada(int idJornada)
        {
            try
            {
                var jornadaEncontrada = _DBContext.Jornada.FirstOrDefault(j => j.IdJornada == idJornada);
                if (jornadaEncontrada != null)
                {
                    jornadaEncontrada.EstadoJornada = !jornadaEncontrada.EstadoJornada;
                    _DBContext.Jornada.Update(jornadaEncontrada);
                    _DBContext.SaveChanges();

                    // Mensaje según el nuevo estado
                    string mensaje = jornadaEncontrada.EstadoJornada
                        ? "El jornada ha sido activado." : "El jornada ha sido desactivado.";
                    AlertUtil.SetAlert(this, "¡Éxito!", mensaje, "success", true);
                }
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }
            return RedirectToAction("Jornada");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarJornada(int idJornada)
        {
            try
            {
                var jornadaEncontrada = _DBContext.Jornada.FirstOrDefault(j => j.IdJornada == idJornada);
                if (jornadaEncontrada != null)
                {
                    _DBContext.Jornada.Remove(jornadaEncontrada);
                    _DBContext.SaveChanges();

                    AlertUtil.SetAlert(this, "¡Éxito!", $"Se ha eliminado de forma definitiva la jornada de la Base de Datos.", "success", true);
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"No se puede eliminar la jornada porque está relacionado con otros registros.", "error", true);
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "¡Error!", $"Ocurrió un error: {ex.Message}", "error");
            }

            return RedirectToAction("Jornada");
        }
    }
}
