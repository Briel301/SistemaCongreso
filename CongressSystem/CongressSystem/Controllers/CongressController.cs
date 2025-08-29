using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongressSystem.Models;
using CongressSystem.ViewModels;
using X.PagedList;
using CongressSystem.Utils;
using X.PagedList.Extensions;

namespace CongressSystem.Controllers
{
    public class CongressController : Controller
    {
        private readonly CongressSystemContext _DBContext;

        public CongressController(CongressSystemContext context)
        {
            _DBContext = context;
        }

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

                // recargando datos de la vista
                modelo.listCongresistas = _DBContext.Congresista
                    .Include(c => c.CodigoAbreviaturaNavigation)
                    .OrderBy(c => c.NombresCongresista)
                    .ToPagedList(1, 5);
                modelo.ListaAbreviaturas = _DBContext.Abreviaturas.ToList();

                return View("Congresista", modelo);
            }
        }


        //delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            try
            {
                var congresista = _DBContext.Congresista.Find(id);
                if (congresista == null)
                {
                    AlertUtil.SetAlert(this, "Error", "No se encontró el congresista", "error");
                    return RedirectToAction(nameof(Congresista));
                }

                _DBContext.Congresista.Remove(congresista);
                _DBContext.SaveChanges();

                AlertUtil.SetAlert(this, "Éxito", "Congresista eliminado correctamente", "success");
            }
            catch (Exception ex)
            {
                AlertUtil.SetAlert(this, "Error", "Error al eliminar el congresista: " + ex.Message, "error");
            }

            return RedirectToAction(nameof(Congresista));
        }

    }
}
