using CongressSystem.Models;

namespace CongressSystem.ViewModels
{
    public class HomePageVM
    {

        public Congreso Congreso { get; set; }
        public List<Exposicion> Congresistas { get; set; }
        public List<ExposicionCarrera> ExposicionCarreras { get; set; }
        public List<ExposicionCarrera> Exposiciones { get; set; }

    }
}
