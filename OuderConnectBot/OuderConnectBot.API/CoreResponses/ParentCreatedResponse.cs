using CardsBot.Core.Models;
using System.Text.Json.Serialization;

namespace CardsBot.API.CoreResponses
{
    public class ParentCreatedResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

        [JsonPropertyName("parent")]
        public OuderModel? Parent { get; set; }

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;
    }
}
