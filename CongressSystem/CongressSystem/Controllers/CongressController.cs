using Microsoft.AspNetCore.Authorization;

using CongressSystem.Models;
using CongressSystem.Services;
using CongressSystem.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using X.PagedList;
using CongressSystem.ViewModels;
using X.PagedList.Extensions;


namespace CongressSystem.Controllers
{

    [Authorize]
    public class CongressController : Controller
    {
        private readonly CongressSystemContext _DBContext;

        public CongressController(CongressSystemContext context)
        {
            _DBContext = context;
        }

        [HttpGet]
        public IActionResult Conferencia(int? page)
        {
            return View();
        }

        //pendiente de vista -> evaluas si es necesario
        [HttpGet]
        public IActionResult Congreso(int? page)
        {
            int pageNumber = page ?? 1;
            int pageSize = 5;

            var congresos = _DBContext.Congresos
                .Include(c => c.IdCicloNavigation)
                .OrderBy(c => c.TituloCongreso)
                .ToPagedList(pageNumber, pageSize);

            var vm = new CongresoVM
            {
                ListaCongresos = congresos,
                oCongreso = new Congreso { EstadoCongreso = true },
                ListaCiclos = _DBContext.Ciclos.ToList()
            };

            return View("Congreso", vm);
        }

        // create post      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Congreso(CongresoVM modelo, IFormFile? LogoCongresoFile)
        {
            ModelState.Remove("oCongreso.IdCicloNavigation");

            if (!ModelState.IsValid || modelo.oCongreso == null)
            {
                AlertUtil.SetAlert(this, "Error", "Datos inválidos para crear el congreso.", "error");
                modelo.ListaCongresos = _DBContext.Congresos
                    .Include(c => c.IdCicloNavigation)
                    .OrderBy(c => c.TituloCongreso)
                    .ToPagedList(1, 5);
                modelo.ListaCiclos = _DBContext.Ciclos.ToList();
                return View("Congreso", modelo);
            }

            try
            {
                if (LogoCongresoFile != null && LogoCongresoFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    LogoCongresoFile.CopyTo(ms);
                    modelo.oCongreso.LogoCongreso = ms.ToArray();
                }

                _DBContext.Congresos.Add(modelo.oCongreso);
                _DBContext.SaveChanges();

                AlertUtil.SetAlert(this, "Éxito", "Se ha agregado un nuevo congreso", "success", timer: 20000);
                return RedirectToAction(nameof(Congreso));
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "Error", "Error al agregar un nuevo congreso: " + ex.Message, "error", timer: 20000);
                modelo.ListaCongresos = _DBContext.Congresos
                    .Include(c => c.IdCicloNavigation)
                    .OrderBy(c => c.TituloCongreso)
                    .ToPagedList(1, 5);
                modelo.ListaCiclos = _DBContext.Ciclos.ToList();
                return View("Congreso", modelo);
            }
        }

        //edit post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditarCongreso(CongresoVM modelo, IFormFile? LogoCongresoFile, IFormFile? FotoDescripcionFile)
        {
            if (modelo?.oCongreso == null)
            {
                AlertUtil.SetAlert(this, "Error", "Datos inválidos para actualizar el congreso", "error");
                return RedirectToAction(nameof(Congreso));
            }

            try
            {
                var congreso = _DBContext.Congresos.Find(modelo.oCongreso.IdCongreso);
                if (congreso == null)
                {
                    AlertUtil.SetAlert(this, "Error", "No se encontró el congreso", "error");
                    return RedirectToAction(nameof(Congreso));
                }

                congreso.TituloCongreso = modelo.oCongreso.TituloCongreso;
                congreso.SubtituloCongreso = modelo.oCongreso.SubtituloCongreso;
                congreso.DescripcionCongreso = modelo.oCongreso.DescripcionCongreso;
                congreso.LugarCongreso = modelo.oCongreso.LugarCongreso;
                congreso.IdCiclo = modelo.oCongreso.IdCiclo;
                congreso.EstadoCongreso = modelo.oCongreso.EstadoCongreso;

                congreso.FechaInicio = modelo.oCongreso.FechaInicio;
                congreso.FechaFin = modelo.oCongreso.FechaFin;
                congreso.DetalleFecha = modelo.oCongreso.DetalleFecha;

                if (LogoCongresoFile != null && LogoCongresoFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    LogoCongresoFile.CopyTo(ms);
                    congreso.LogoCongreso = ms.ToArray();
                }

                if (FotoDescripcionFile != null && FotoDescripcionFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    FotoDescripcionFile.CopyTo(ms);
                    congreso.FotoDescripcion = ms.ToArray();
                }

                _DBContext.SaveChanges();

                AlertUtil.SetAlert(this, "Éxito", "Congreso actualizado correctamente", "success");
                return RedirectToAction(nameof(Congreso));
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "Error", $"Error al actualizar el congreso: {ex.Message}", "error");

                modelo.ListaCongresos = _DBContext.Congresos
                    .Include(c => c.IdCicloNavigation)
                    .OrderBy(c => c.TituloCongreso)
                    .ToPagedList(1, 5);
                modelo.ListaCiclos = _DBContext.Ciclos.ToList();

                return View("Congreso", modelo);
            }
        }

        // delete post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarCongreso(int id)
        {
            try
            {
                var congreso = _DBContext.Congresos.Find(id);
                if (congreso == null)
                {
                    AlertUtil.SetAlert(this, "Error", "No se encontró el congreso", "error");
                    return RedirectToAction(nameof(Congreso));
                }

                _DBContext.Congresos.Remove(congreso);
                _DBContext.SaveChanges();

                AlertUtil.SetAlert(this, "Éxito", "Congreso eliminado correctamente", "success");
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "Error", "Error al eliminar el congreso: " + ex.Message, "error");
            }

            return RedirectToAction(nameof(Congreso));
        }

        //CONGRESISTA
        //index
        [HttpGet]
        public IActionResult Congresista(int? page)
        {
            int pageNumber = page ?? 1;
            int pageSize = 5;

            var lista = _DBContext.Abreviaturas.ToList();
            foreach (var ab in lista)
            {
                Console.WriteLine($"Código: {ab.CodigoAbreviatura}, Desc: {ab.Abreviatura1}");
            }

            var congresistas = _DBContext.Congresista
                .Include(c => c.CodigoAbreviaturaNavigation)
                .OrderBy(c => c.NombresCongresista)
                .ToPagedList(pageNumber, pageSize);

            var listaAbreviaturas = _DBContext.Congresista
                .Select(c => c.CodigoAbreviaturaNavigation)
                .Distinct()
                .ToList();

            var vm = new CongresistaVM
            {
                listCongresistas = congresistas,
                oCongresista = new Congresistum()
                {
                    EstadoCongresista = true
                } ,
                ListaAbreviaturas = _DBContext.Abreviaturas.ToList()
            };

            return View("Congresista", vm);
        }

        //create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Congresista(CongresistaVM modelo)
        {
            try
            {
                var nuevoCongresista = new Congresistum
                {
                    NombresCongresista = modelo.oCongresista.NombresCongresista,
                    CodigoAbreviatura = modelo.oCongresista.CodigoAbreviatura,
                    BiografiaCongresista = modelo.oCongresista.BiografiaCongresista ?? "",
                    ProfesionConferencista = modelo.oCongresista.ProfesionConferencista ?? "",
                    FotoCongresista = modelo.oCongresista.FotoCongresista,
                    EstadoCongresista = true
                };

                _DBContext.Congresista.Add(nuevoCongresista);
                _DBContext.SaveChanges();

                AlertUtil.SetAlert(this, "Exito", "Se ha agregado un nuevo congresista", "success", timer: 20000);
                return RedirectToAction(nameof(Congresista));
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "Error", "Error al agregar un nuevo congresista: " + ex.Message, "error", timer: 20000);
                modelo.ListaAbreviaturas = _DBContext.Abreviaturas.ToList(); 

                return View("Congresista", modelo);
            }
        }

        // Editar congresista
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(CongresistaVM modelo)
        {
            if (modelo?.oCongresista == null)
            {
                AlertUtil.SetAlert(this, "Error", "Datos inválidos para actualizar el congresista", "error");
                return RedirectToAction(nameof(Congresista));
            }

            try
            {
                var congresista = _DBContext.Congresista.Find(modelo.oCongresista.CodigoCongresista);
                if (congresista == null)
                {
                    AlertUtil.SetAlert(this, "Error", "No se encontró el congresista", "error");
                    return RedirectToAction(nameof(Congresista));
                }

                congresista.NombresCongresista = modelo.oCongresista.NombresCongresista;
                congresista.CodigoAbreviatura = modelo.oCongresista.CodigoAbreviatura;
                congresista.BiografiaCongresista = modelo.oCongresista.BiografiaCongresista ?? "";
                congresista.ProfesionConferencista = modelo.oCongresista.ProfesionConferencista ?? "";
                congresista.EstadoCongresista = modelo.oCongresista.EstadoCongresista;

                if (modelo.oCongresista.FotoCongresista != null)
                {
                    congresista.FotoCongresista = modelo.oCongresista.FotoCongresista;
                }

                _DBContext.SaveChanges();

                AlertUtil.SetAlert(this, "Éxito", "Congresista actualizado correctamente", "success");
                return RedirectToAction(nameof(Congresista));
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "Error", $"Error al actualizar el congresista: {ex.Message}", "error");

                modelo.listCongresistas = _DBContext.Congresista
                    .Include(c => c.CodigoAbreviaturaNavigation)
                    .OrderBy(c => c.NombresCongresista)
                    .ToPagedList(1, 5);
                modelo.ListaAbreviaturas = _DBContext.Abreviaturas.ToList();

                return View("Congresista", modelo);
            }
        }

        [HttpGet]
        public IActionResult Ticket()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Asistencia()
        {
            return View();
        }

    }
}
