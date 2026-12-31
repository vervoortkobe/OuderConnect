using System.Text.Json;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public class AnimationCardBuilder
    {
        public static string Build()
        {
            var body = new List<object>
            {
                new
                {
                    type = "TextBlock",
                    text = "Adaptive Card",
                    weight = "Bolder",
                    size = "Large"
                },
                new
                {
                    type = "TextBlock",
                    text = "GIF Animation",
                    weight = "Default",
                    size = "Medium"
                },
                new
                {
                    type = "Image",
                    url = "http://i.giphy.com/Ki55RUbOV5njy.gif",
                    size = "Large",
                    altText = "Robot Image"
                }
            };

            var actions = new List<object>
            {
                new
                {
                    type = "Action.OpenUrl",
                    title = "View GIF",
                    url = "http://i.giphy.com/Ki55RUbOV5njy.gif"
                }
            };

            var adaptiveCard = new Dictionary<string, object>
            {
                ["$schema"] = "http://adaptivecards.io/schemas/adaptive-card.json",
                ["type"] = "AdaptiveCard",
                ["version"] = "1.0",
                ["body"] = body,
                ["actions"] = actions
            };

            return JsonSerializer.Serialize(adaptiveCard, new JsonSerializerOptions());
        }
    }
}
