using CongressSystem.Models;
using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace CongressSystem.Controllers
{
    [Authorize]
    public class PensumController : Controller
    {
        private readonly CongressSystemContext _DBContext;

        public PensumController(CongressSystemContext context)
        {
            _DBContext = context;
        }

        [HttpGet]
        [Authorize(Roles = "1,2")]
        public IActionResult Pensum(int? page)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var lista = _DBContext.Pensums.Include(c => c.IdCarreraNavigation)
                .Include(s => s.IdSemestreNavigation)
                .Include(j => j.IdJornadaNavigation).AsQueryable();
            var pagedList = lista.ToPagedList(pageNumber, pageSize);


            return View(pagedList);
        }

        //falta vista -> posible fusion con pensum
        [HttpGet]
        public IActionResult DetallePensum()
        {
            return View();
        }


    }
}
