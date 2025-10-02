using CongressSystem.Models;
using X.PagedList;

namespace CongressSystem.ViewModels
{
    public class ConferenciaCarreraVM
    {

        public Exposicion oConferencia { get; set; } = null!;
        public IPagedList<ExposicionCarrera> Carreras { get; set; } = null!;

    }
}
