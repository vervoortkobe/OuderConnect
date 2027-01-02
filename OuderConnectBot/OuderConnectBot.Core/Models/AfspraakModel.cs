using System.Text.Json.Serialization;

namespace CardsBot.Core.Models
{
    public class AfspraakModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("kindId")]
        public int KindId { get; set; }

        [JsonPropertyName("kindNaam")]
        public string? KindNaam { get; set; }

        [JsonPropertyName("klas")]
        public string? Klas { get; set; }

        [JsonPropertyName("ouderId")]
        public int OuderId { get; set; }

        [JsonPropertyName("ouderNaam")]
        public string? OuderNaam { get; set; }

        [JsonPropertyName("ouderEmail")]
        public string? OuderEmail { get; set; }

        [JsonPropertyName("leerkrachtId")]
        public int LeerkrachtId { get; set; }

        [JsonPropertyName("leerkrachtNaam")]
        public string LeerkrachtNaam { get; set; } = string.Empty;

        [JsonPropertyName("vakId")]
        public int VakId { get; set; }

        [JsonPropertyName("vakNaam")]
        public string? VakNaam { get; set; }

        [JsonPropertyName("onderwerp")]
        public string Onderwerp { get; set; } = string.Empty;

        [JsonPropertyName("datumTijd")]
        public DateTime DatumTijd { get; set; }

        [JsonPropertyName("modus")]
        public string Modus { get; set; } = string.Empty; // "Fysiek" of "Online"

        [JsonPropertyName("locatie")]
        public string Locatie { get; set; } = string.Empty; // klaslokaal of Teams URL

        // Door de bot berekende herinnering voor toekomstige afspraken (niet afkomstig van de API).
        [JsonPropertyName("herinnering")]
        public string? Herinnering { get; set; }
    }
}
