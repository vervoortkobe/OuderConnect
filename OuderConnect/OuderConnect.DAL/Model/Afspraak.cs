namespace OuderConnect.DAL
{
    public class Afspraak
    {
        public int Id { get; set; }

        public int KindId { get; set; }

        public Kind Kind { get; set; } = null!;

        public string LeerkrachtNaam { get; set; } = string.Empty;

        public string Onderwerp { get; set; } = string.Empty;

        public DateTime DatumTijd { get; set; }

        public string Modus { get; set; } = string.Empty; // "Fysiek" or "Online"

        public string Locatie { get; set; } = string.Empty; // klaslokaal of Teams URL

        public string? AfbeeldingPfad { get; set; }
    }
}