using System.Text.Json.Serialization;

namespace CardsBot.API.CoreResponses
{
    public class DoubleBookingResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

        [JsonPropertyName("conflict")]
        public ConflictInfo? Conflict { get; set; }

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;
    }

    public class ConflictInfo
    {
        [JsonPropertyName("melding")]
        public string Melding { get; set; } = string.Empty;
    }
}
