namespace CardsBot.Core.Models
{
    public class AfspraakModel
    {
        public int Id { get; set; }

        public int KindId { get; set; }

        public string LeerkrachtNaam { get; set; } = string.Empty;

        public string Onderwerp { get; set; } = string.Empty;

        public DateTime DatumTijd { get; set; }

        public string Modus { get; set; } = string.Empty; // "Fysiek" or "Online"

        public string Locatie { get; set; } = string.Empty; // klaslokaal of Teams URL
    }
}