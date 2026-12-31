using CardsBot.Core.Models;
using System.Text.Json.Serialization;

namespace CardsBot.API.CoreResponses
{
    public class DishesResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

        [JsonPropertyName("dishes")]
        public List<DishModel> Dishes { get; set; } = [];

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;
    }
}
