namespace Application.CQRS.Afspraken;

/// <summary>
/// DTO voor een oudercontact-afspraak tussen een ouder (van een kind) en een leerkracht.
/// </summary>
public class AfspraakDTO
{
    public int Id { get; set; }

    public int KindId { get; set; }

    public string? KindNaam { get; set; }

    public string? Klas { get; set; }

    public int OuderId { get; set; }

    public string? OuderNaam { get; set; }

    public string? OuderEmail { get; set; }

    public int LeerkrachtId { get; set; }

    public string LeerkrachtNaam { get; set; } = string.Empty;

    public int VakId { get; set; }

    public string? VakNaam { get; set; }

    public string Onderwerp { get; set; } = string.Empty;

    public DateTime DatumTijd { get; set; }

    public string Modus { get; set; } = string.Empty; // "Fysiek" or "Online"

    public string Locatie { get; set; } = string.Empty; // klaslokaal of Teams URL
}
