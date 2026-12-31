using CardsBot.API.CoreResponses;
using System.Text.Json;

namespace CardsBot.API.AdaptiveCardBuilders
{
    public class ReservationCardBuilder
    {

        public static string Build(ReservationResponse response)
        {

            var body = new List<object>();

            body.Add(new
            {
                type = "Container",
                style = "emphasis",
                spacing = "Medium",
                items = new object[]
                {
                    new
                    {
                        type = "ColumnSet",
                        columns = new object[]
                        {
                            new
                            {
                                type = "Column",
                                width = "auto",
                                items = new object[]
                                {
                                    new
                                    {
                                        type = "Image",
                                        url = "https://cdn-icons-png.flaticon.com/512/845/845646.png", //  reservation icon
                                        size = "Small",
                                        altText = "Reservation confirmed",
                                        pixelWidth = 40,
                                        pixelHeight = 40
                                    }
                                }
                            },
                            new
                            {
                                type = "Column",
                                width = "stretch",
                                items = new object[]
                                {
                                    new
                                    {
                                        type = "TextBlock",
                                        text = "Reservation Confirmed",
                                        weight = "Bolder",
                                        size = "Large",
                                        color = "Accent",
                                        wrap = true
                                    },
                                    new
                                    {
                                        type = "TextBlock",
                                        text = response.Answer,
                                        wrap = true,
                                        spacing = "Small"
                                    }
                                }
                            }
                        }
                    }
                        }
            });

            if (response.Reservation != null)
            {
                body.Add(new
                {
                    type = "Container",
                    spacing = "Medium",
                    style = "default",
                    items = new object[]
                    {
                        new
                        {
                            type = "TextBlock",
                            text = "🏨 Reservation Details",
                            weight = "Bolder",
                            size = "Medium",
                            color = "Accent",
                            wrap = true,
                            spacing = "Small"
                        },
                        new
                        {
                            type = "FactSet",
                            facts = new object[]
                            {
                                new { title = "👤 Name:", value = response.Reservation.Name },
                                new { title = "📆 Date:", value = DateTime.TryParse(response.Reservation.Date, out var date)
                                    ? date.ToString("MMMM dd, yyyy")
                                    : response.Reservation.Date },
                                new { title = "🍽️ Guests:", value = response.Reservation.Count }
                            }
                        }
                    },
                    separator = true
                });
            }

            body.Add(new
            {
                type = "TextBlock",
                text = response.Question,
                wrap = true,
                spacing = "Medium"
            });

            var adaptiveCard = new Dictionary<string, object>
            {
                ["$schema"] = "http://adaptivecards.io/schemas/adaptive-card.json",
                ["type"] = "AdaptiveCard",
                ["version"] = "1.0",
                ["body"] = body
            };

            return JsonSerializer.Serialize(adaptiveCard, new JsonSerializerOptions());
        }
    }

}
