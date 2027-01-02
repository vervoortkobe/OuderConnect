using System.Text.Json.Serialization;

namespace CardsBot.Core.Models
{
    public class OuderModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("naam")]
        public string Naam { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("telefoonNummer")]
        public string TelefoonNummer { get; set; } = string.Empty;

        [JsonPropertyName("voorkeur")]
        public string Voorkeur { get; set; } = string.Empty; // "Fysiek" of "Online"

        [JsonPropertyName("kinderen")]
        public List<KindModel>? Kinderen { get; set; }
    }
}
