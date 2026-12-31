using CardsBot.API.Models;

namespace CardsBot.API.CoreResponses
{
    public class OpeningHoursResponse
    {
        public string HeaderImageUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<OpeningHourModel> OpeningHours { get; set; } = [];
    }
}
