using System.Text.Json.Serialization;

namespace CardsBot.Core.Models
{
    public class BeschikbareSlotsModel
    {
        [JsonPropertyName("leerkrachtNaam")]
        public string LeerkrachtNaam { get; set; } = string.Empty;

        [JsonPropertyName("datum")]
        public string Datum { get; set; } = string.Empty;

        [JsonPropertyName("beschikbareTijden")]
        public List<string> BeschikbareTijden { get; set; } = new();

        [JsonPropertyName("bezetteTijden")]
        public List<string> BezetteTijden { get; set; } = new();
    }
}
