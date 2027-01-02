using System.Text.Json.Serialization;

namespace CardsBot.Core.Models
{
    public class AfspraakModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("kindId")]
        public int KindId { get; set; }

        [JsonPropertyName("leerkrachtNaam")]
        public string LeerkrachtNaam { get; set; } = string.Empty;

        [JsonPropertyName("onderwerp")]
        public string Onderwerp { get; set; } = string.Empty;

        [JsonPropertyName("datumTijd")]
        public DateTime DatumTijd { get; set; }

        [JsonPropertyName("modus")]
        public string Modus { get; set; } = string.Empty; // "Fysiek" of "Online"

        [JsonPropertyName("locatie")]
        public string Locatie { get; set; } = string.Empty; // klaslokaal of Teams URL
    }
}
