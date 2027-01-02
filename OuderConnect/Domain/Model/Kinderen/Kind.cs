using Domain.Model.Afspraken;
using Domain.Model.Ouders;
using Domain.Model.Resultaten;

namespace Domain.Model.Kinderen;

public class Kind
{
    public int Id { get; set; }

    public string Naam { get; set; } = string.Empty;

    public string Klas { get; set; } = string.Empty;

    public int OuderId { get; set; }

    public Ouder Ouder { get; set; } = null!;

    public ICollection<Afspraak> Afspraken { get; set; } = new List<Afspraak>();

    public ICollection<Resultaat> Resultaten { get; set; } = new List<Resultaat>();
}
