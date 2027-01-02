using Application.CQRS.Resultaten;

namespace Application.CQRS.Kinderen;

public class KindDTO
{
    public int Id { get; set; }

    public string Naam { get; set; } = string.Empty;

    public string Klas { get; set; } = string.Empty;

    public int OuderId { get; set; }

    public List<ResultaatDTO> Resultaten { get; set; } = new();
}
