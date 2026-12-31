using System.Text.Json;

namespace CardsBot.Core.Tools;

public enum CardSectionType
{
    TextBlock,
    Image,
    FactSet,
    ColumnSet
}

public static class CardSection
{
    public static string TextBlock(string text, string? size = null, string? weight = null, bool wrap = true, string? spacing = null)
    {
        var obj = new Dictionary<string, object>
        {
            ["type"] = "TextBlock",
            ["text"] = text,
            ["wrap"] = wrap
        };
        if (size != null) obj["size"] = size;
        if (weight != null) obj["weight"] = weight;
        if (spacing != null) obj["spacing"] = spacing;
        return JsonSerializer.Serialize(obj);
    }

    public static string Image(string url, string? altText = null, string? size = null)
    {
        var obj = new Dictionary<string, object>
        {
            ["type"] = "Image",
            ["url"] = url
        };
        if (altText != null) obj["altText"] = altText;
        if (size != null) obj["size"] = size;
        return JsonSerializer.Serialize(obj);
    }

    public static string FactSet(List<(string title, string value)> facts, string? spacing = null)
    {
        var factsArray = new List<object>();
        foreach (var (title, value) in facts)
        {
            factsArray.Add(new Dictionary<string, object> { ["title"] = title, ["value"] = value });
        }
        var obj = new Dictionary<string, object> { ["type"] = "FactSet", ["facts"] = factsArray };
        if (spacing != null) obj["spacing"] = spacing;
        return JsonSerializer.Serialize(obj);
    }
}

public class AdaptiveCardBuilder
{
    private List<string> _body = new();
    private string _schema = "http://adaptivecards.io/schemas/adaptive-card.json";
    private string _type = "AdaptiveCard";
    private string _version = "1.5";

    public AdaptiveCardBuilder AddSection(string sectionJson)
    {
        _body.Add(sectionJson);
        return this;
    }

    public AdaptiveCardBuilder AddTextBlock(string text, string? size = null, string? weight = null, bool wrap = true, string? spacing = null)
        => AddSection(CardSection.TextBlock(text, size, weight, wrap, spacing));

    public AdaptiveCardBuilder AddImage(string url, string? altText = null, string? size = null)
        => AddSection(CardSection.Image(url, altText, size));

    public AdaptiveCardBuilder AddFactSet(List<(string title, string value)> facts, string? spacing = null)
        => AddSection(CardSection.FactSet(facts, spacing));

    public string Build()
    {
        var card = new Dictionary<string, object>
        {
            ["$schema"] = _schema,
            ["type"] = _type,
            ["version"] = _version,
            ["body"] = _body
        };

        return JsonSerializer.Serialize(card, new JsonSerializerOptions { PropertyNamingPolicy = null });
    }
}