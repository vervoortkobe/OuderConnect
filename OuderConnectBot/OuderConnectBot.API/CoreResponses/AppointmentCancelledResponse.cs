using System.Text.Json.Serialization;

namespace CardsBot.API.CoreResponses
{
    public class AppointmentCancelledResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

        [JsonPropertyName("cancelled")]
        public CancelledInfo? Cancelled { get; set; }

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;
    }

    public class CancelledInfo
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
    }
}
