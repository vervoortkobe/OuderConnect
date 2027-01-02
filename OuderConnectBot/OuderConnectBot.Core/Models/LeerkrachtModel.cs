using System.Text.Json.Serialization;

namespace CardsBot.Core.Models
{
    public class LeerkrachtModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("naam")]
        public string Naam { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("vakId")]
        public int VakId { get; set; }

        [JsonPropertyName("vak")]
        public string Vak { get; set; } = string.Empty;

        [JsonPropertyName("klas")]
        public string Klas { get; set; } = string.Empty;

        [JsonPropertyName("isKlastitularis")]
        public bool IsKlastitularis { get; set; }

        [JsonPropertyName("lokaal")]
        public string Lokaal { get; set; } = string.Empty;

        [JsonPropertyName("fotoUrl")]
        public string FotoUrl { get; set; } = string.Empty;

        [JsonPropertyName("teamsUrl")]
        public string TeamsUrl { get; set; } = string.Empty;
    }
}
