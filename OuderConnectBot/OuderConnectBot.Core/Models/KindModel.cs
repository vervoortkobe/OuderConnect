using System.Text.Json.Serialization;

namespace CardsBot.Core.Models
{
    public class KindModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("naam")]
        public string Naam { get; set; } = string.Empty;

        [JsonPropertyName("klas")]
        public string Klas { get; set; } = string.Empty;

        [JsonPropertyName("ouderId")]
        public int OuderId { get; set; }

        [JsonPropertyName("resultaten")]
        public List<ResultaatModel> Resultaten { get; set; } = new();
    }
}
