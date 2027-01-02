using System.Text.Json.Serialization;

namespace CardsBot.Core.Models
{
    /// <summary>
    /// Anoniem bezettingsoverzicht van de tijdsloten van een leerkracht op één datum.
    /// De API geeft hierbij geen namen van ouders of kinderen terug.
    /// </summary>
    public class TimeslotOverzichtModel
    {
        [JsonPropertyName("leerkrachtId")]
        public int LeerkrachtId { get; set; }

        [JsonPropertyName("datum")]
        public string Datum { get; set; } = string.Empty;

        [JsonPropertyName("pauzeStart")]
        public string PauzeStart { get; set; } = string.Empty;

        [JsonPropertyName("pauzeEind")]
        public string PauzeEind { get; set; } = string.Empty;

        [JsonPropertyName("slots")]
        public List<TimeslotModel> Slots { get; set; } = new();
    }
}
