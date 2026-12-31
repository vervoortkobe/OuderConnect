namespace CardsBot.Core.Models
{
    public class KindModel
    {
        public int Id { get; set; }

        public string Naam { get; set; } = string.Empty;

        public string Klas { get; set; } = string.Empty;

        public int OuderId { get; set; }
    }
}