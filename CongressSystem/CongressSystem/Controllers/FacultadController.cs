//using Microsoft.AspNetCore.Mvc;
//using CongressSystem.Models;
//using Microsoft.EntityFrameworkCore;
//using System.Threading.Tasks;

//namespace CongressSystem.Controllers
//{
//    public class FacultadController : Controller
//    {
//        private readonly CongressSystemContext _DBContext;

//        public FacultadController(CongressSystemContext context)    
//        {
//            _DBContext = context;
//        }

//        //[HttpGet]
//        //public async Task<IActionResult> Facultad()
//        //{
//        //    var facultades = await _DBContext.Facultads.ToListAsync();
//        //    return View("facultad");
//        //}

//        public async Task<IActionResult> Facultad()
//        {
//            var facultades = await _DBContext.Facultads.ToListAsync();
//            return View("Facultad", facultades);
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using CongressSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CongressSystem.Controllers
{
    public class FacultadController : Controller
    {
        private readonly CongressSystemContext _DBContext;

        public FacultadController(CongressSystemContext context)
        {
            _DBContext = context;
        }

        // Acción que devuelve la vista principal con la lista de facultades
        [HttpGet]
        public async Task<IActionResult> facultad()
        {
            List<Facultad> ListaFacultades = await _DBContext.Facultads.ToListAsync();
            return View("Facultad", ListaFacultades);
        }

        // Devuelve una vista parcial para el modal de agregar
        [HttpGet]
        public IActionResult Agregar()
        {
            return PartialView("_FacultadModal", new Facultad());
        }

        // Maneja la creación de una nueva facultad
        [HttpPost]
        public async Task<IActionResult> Agregar(Facultad facultad)
        {
                await _DBContext.Facultads.AddAsync(facultad);
                await _DBContext.SaveChangesAsync();
            return PartialView("_FacultadModal", facultad);
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Facultad facultad = await _DBContext.Facultads.FirstAsync(e => e.IdFacultad == id);
            return PartialView("_FacultadModal", facultad);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Facultad facultad)
        {
            if (ModelState.IsValid)
            {
                _DBContext.Facultads.Update(facultad);
                await _DBContext.SaveChangesAsync();
                return Json(new { success = true, message = "Facultad editada correctamente." });
            }
            return PartialView("_FacultadModal", facultad);
        }

        //eliminación
        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            Facultad facultad = await _DBContext.Facultads.FirstAsync(e => e.IdFacultad == id);
            _DBContext.Facultads.Remove(facultad);
            await _DBContext.SaveChangesAsync();
            return PartialView("_FacultadModal", facultad);
        }
    }
}

