using CongressSystem.Models;
using X.PagedList;
using System.Collections.Generic;

namespace CongressSystem.ViewModels
{
    public class ComentariosVM
    {
        public Exposicion oConferencia { get; set; } = null!;
        public IPagedList<Asistencium> comentarios { get; set; } = null!;
        public List<int> TodasCalificaciones { get; set; } = new List<int>();
    }
}
