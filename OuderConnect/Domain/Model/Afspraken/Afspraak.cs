using Domain.Model.Kinderen;
using Domain.Model.Leerkrachten;

namespace Domain.Model.Afspraken;

/// <summary>
/// Een oudercontact-afspraak: een gesprek tussen een ouder (via zijn/haar kind) en een leerkracht.
/// </summary>
public class Afspraak
{
    public int Id { get; set; }

    public int KindId { get; set; }

    public Kind Kind { get; set; } = null!;

    public int LeerkrachtId { get; set; }

    public Leerkracht Leerkracht { get; set; } = null!;

    public string Onderwerp { get; set; } = string.Empty;

    public DateTime DatumTijd { get; set; }

    public string Modus { get; set; } = string.Empty; // "Fysiek" or "Online"

    public string Locatie { get; set; } = string.Empty; // klaslokaal of Teams URL
}
