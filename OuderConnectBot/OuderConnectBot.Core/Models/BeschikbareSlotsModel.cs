using System.Text.Json.Serialization;

namespace CardsBot.Core.Models
{
    public class BeschikbareSlotsModel
    {
        [JsonPropertyName("leerkrachtNaam")]
        public string LeerkrachtNaam { get; set; } = string.Empty;

        [JsonPropertyName("datum")]
        public string Datum { get; set; } = string.Empty;

        [JsonPropertyName("pauzeStart")]
        public string PauzeStart { get; set; } = string.Empty;

        [JsonPropertyName("pauzeEind")]
        public string PauzeEind { get; set; } = string.Empty;

        [JsonPropertyName("pauzeTijd")]
        public string PauzeTijd { get; set; } = string.Empty;

        [JsonPropertyName("beschikbareTijden")]
        public List<string> BeschikbareTijden { get; set; } = new();

        [JsonPropertyName("bezetteTijden")]
        public List<string> BezetteTijden { get; set; } = new();

        [JsonPropertyName("slots")]
        public List<TimeslotModel> Slots { get; set; } = new();

        // Vooraf opgemaakt overzicht (inclusief pauze en bezette tijdsloten) dat de bot letterlijk kan tonen.
        [JsonPropertyName("overzicht")]
        public string Overzicht { get; set; } = string.Empty;
    }
}
