using CongressSystem.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CongressSystem.ViewModels
{
    public class RecordVM
    {

        //arreglar este modelo para nostrar alertas

        public Persona oPersona { get; set; }

        public int? idFacu { get; set; }
        

        // Listas para dropdowns en la vista
        public IEnumerable<SelectListItem> Facultades { get; set; }
        public IEnumerable<SelectListItem> Carreras { get; set; }

    }
}
