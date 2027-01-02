using Application.CQRS.Vakken;

namespace Application.CQRS.Leerkrachten;

public class LeerkrachtDTO
{
    public int Id { get; set; }

    public string Naam { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public List<VakDTO> Vakken { get; set; } = new();

    public string Klas { get; set; } = string.Empty;

    public bool IsKlastitularis { get; set; }

    public string Lokaal { get; set; } = string.Empty;

    public string FotoUrl { get; set; } = string.Empty;

    public string TeamsUrl { get; set; } = string.Empty;
}
