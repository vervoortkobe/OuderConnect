namespace Application.CQRS.Afspraken;

/// <summary>
/// Eén tijdslot in het oudercontactoverzicht, inclusief de pauze. Bevat geen namen van ouders of kinderen.
/// Status is "Vrij", "Bezet" of "Pauze"; alleen een vrij tijdslot heeft Beschikbaar = true.
/// </summary>
public class TimeslotDTO
{
    public string StartTijd { get; set; } = string.Empty;

    public string EindTijd { get; set; } = string.Empty;

    public string Tijdslot { get; set; } = string.Empty;

    public bool Bezet { get; set; }

    public bool Pauze { get; set; }

    public bool Beschikbaar { get; set; }

    public string Status { get; set; } = string.Empty;
}
