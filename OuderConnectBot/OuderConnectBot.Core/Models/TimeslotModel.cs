using System.Text.Json.Serialization;

namespace CardsBot.Core.Models
{
    public class TimeslotModel
    {
        [JsonPropertyName("startTijd")]
        public string StartTijd { get; set; } = string.Empty;

        [JsonPropertyName("eindTijd")]
        public string EindTijd { get; set; } = string.Empty;

        [JsonPropertyName("tijdslot")]
        public string Tijdslot { get; set; } = string.Empty;

        [JsonPropertyName("bezet")]
        public bool Bezet { get; set; }

        [JsonPropertyName("pauze")]
        public bool Pauze { get; set; }

        [JsonPropertyName("beschikbaar")]
        public bool Beschikbaar { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;
    }
}
