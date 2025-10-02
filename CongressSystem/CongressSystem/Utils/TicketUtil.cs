namespace CongressSystem.Utils
{
    public class TicketUtil
    {

        public static string GenerateTicketNumber(int? idCongreso)
        {    
            string aleatorio = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
            int id = idCongreso ?? 0;
            string sufijo = $"{id:D3}";
            return $"{aleatorio}-{sufijo}";
        }


    }
}
