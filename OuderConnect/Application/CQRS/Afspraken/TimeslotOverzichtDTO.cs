namespace Application.CQRS.Afspraken;

/// <summary>
/// Anoniem bezettingsoverzicht van de tijdsloten van één leerkracht op één datum.
/// Bevat alle tijdsloten, inclusief de pauze van 19:20 tot 19:40.
/// </summary>
public class TimeslotOverzichtDTO
{
    public int LeerkrachtId { get; set; }

    public string Datum { get; set; } = string.Empty;

    public string PauzeStart { get; set; } = "19:20";

    public string PauzeEind { get; set; } = "19:40";

    public List<TimeslotDTO> Slots { get; set; } = new();
}
