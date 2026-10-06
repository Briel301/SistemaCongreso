using CongressSystem.Models;

namespace CongressSystem.ViewModels
{
    public class HomePageVM
    {

        public Congreso Congreso { get; set; }
        public List<Exposicion> Congresistas { get; set; }
        public List<ExposicionCarrera> ExposicionCarreras { get; set; }
        public List<ExposicionCarrera> Exposiciones { get; set; }

        public int TotalConferencias { get; set; }
        public int TotalConferencistas { get; set; }
        public int TotalDias { get; set; }
        public int TotalCarreras { get; set; }

    }
}
