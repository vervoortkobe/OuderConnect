using System.Text.Json.Serialization;

namespace CardsBot.Core.Models
{
    public class ReservationModel
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("date")]
        public string Date { get; set; } = string.Empty;

        [JsonPropertyName("count")]
        public string Count { get; set; } = string.Empty;
    }
}
