using Domain.Model.Leerkrachten;

namespace Domain.Model.Vakken;

/// <summary>
/// Een schoolvak (bijvoorbeeld Wiskunde of Frans). Leerkrachten geven les in een vak.
/// </summary>
public class Vak
{
    public int Id { get; set; }

    public string Naam { get; set; } = string.Empty;

    public ICollection<Leerkracht> Leerkrachten { get; set; } = new List<Leerkracht>();
}
