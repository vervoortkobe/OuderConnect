using System.Text.Json.Serialization;

namespace CardsBot.Core.Models
{
    public class VakModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("naam")]
        public string Naam { get; set; } = string.Empty;
    }
}
