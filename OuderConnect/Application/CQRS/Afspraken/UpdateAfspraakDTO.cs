namespace Application.CQRS.Afspraken;

public class UpdateAfspraakDTO
{
    public string? LeerkrachtNaam { get; set; }

    public int? LeerkrachtId { get; set; }

    public string? VakNaam { get; set; }

    public int? VakId { get; set; }

    public string? Onderwerp { get; set; }

    public DateTime? DatumTijd { get; set; }

    public string? Modus { get; set; }

    public string? Locatie { get; set; }

    public int? KindId { get; set; }
}
