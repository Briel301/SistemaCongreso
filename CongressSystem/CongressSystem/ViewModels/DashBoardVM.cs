using CongressSystem.Models;

namespace CongressSystem.ViewModels
{
    public class DashBoardVM
    {
        public string ciclo { get; set; }

        public byte[]? LogoCongreso { get; set; }

        public string NombreCongreso { get; set; } 
        
        public string LugarCongreso { get; set; }
        
        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public int CantidadConferencias { get; set; }

        public int CantidadCongresistas { get; set; }

        public int TotalTickets { get; set; }

        public int TicketsRegistrados { get; set; }

        public int TicketsPendientes { get; set; }

        public int CantidadPersonas { get; set; }


    }
}
