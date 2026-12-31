using CardsBot.Core.Models;
using System.Text.Json.Serialization;

namespace CardsBot.API.CoreResponses
{
    public class ReservationResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

        [JsonPropertyName("reservation")]
        public ReservationModel? Reservation { get; set; }

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;
    }
}
