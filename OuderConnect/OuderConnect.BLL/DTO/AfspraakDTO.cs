using System.ComponentModel.DataAnnotations;

namespace OuderConnect.BLL.DTO
{
    public sealed class AfspraakDTO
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