using Domain.Model.Afspraken;

namespace Domain.Model.Leerkrachten;

public class Leerkracht
{
    public int Id { get; set; }

    public string Naam { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Vak { get; set; } = string.Empty;

    public string Klas { get; set; } = string.Empty;

    public bool IsKlastitularis { get; set; }

    public string Lokaal { get; set; } = string.Empty;

    public string FotoUrl { get; set; } = string.Empty;

    public string TeamsUrl { get; set; } = string.Empty;

    public ICollection<Afspraak> Afspraken { get; set; } = new List<Afspraak>();
}
