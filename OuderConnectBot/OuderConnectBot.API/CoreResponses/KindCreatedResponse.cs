using CardsBot.Core.Models;
using System.Text.Json.Serialization;

namespace CardsBot.API.CoreResponses
{
    public class KindCreatedResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

        [JsonPropertyName("kind")]
        public KindModel? Kind { get; set; }

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;
    }
}
