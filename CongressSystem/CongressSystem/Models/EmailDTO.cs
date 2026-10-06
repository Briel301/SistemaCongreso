namespace CongressSystem.Models
{
    public class EmailDTO
    {
        public string To { get; set; }

        public string Subject { get; set; }

        public string Body { get; set; }

        public Dictionary<string, string>? LinkedResources { get; set; }
    }
}
