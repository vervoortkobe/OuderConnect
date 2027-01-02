namespace Application.CQRS.Resultaten;

public class ResultaatDTO
{
    public int Id { get; set; }

    public int KindId { get; set; }

    public string KindNaam { get; set; } = string.Empty;

    public int VakId { get; set; }

    public string VakNaam { get; set; } = string.Empty;

    public decimal Punt { get; set; } // 0 tot 20
}
