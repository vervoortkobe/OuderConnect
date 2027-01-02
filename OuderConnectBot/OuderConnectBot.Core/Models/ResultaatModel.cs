using System.Text.Json.Serialization;

namespace CardsBot.Core.Models
{
    public class ResultaatModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("kindId")]
        public int KindId { get; set; }

        [JsonPropertyName("kindNaam")]
        public string KindNaam { get; set; } = string.Empty;

        [JsonPropertyName("vakId")]
        public int VakId { get; set; }

        [JsonPropertyName("vakNaam")]
        public string VakNaam { get; set; } = string.Empty;

        [JsonPropertyName("punt")]
        public decimal Punt { get; set; }
    }
}
