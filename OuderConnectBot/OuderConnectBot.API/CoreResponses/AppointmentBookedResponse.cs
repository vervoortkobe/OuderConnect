using CardsBot.Core.Models;
using System.Text.Json.Serialization;

namespace CardsBot.API.CoreResponses
{
    public class AppointmentBookedResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

        [JsonPropertyName("appointment")]
        public AfspraakModel? Appointment { get; set; }

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;
    }
}
