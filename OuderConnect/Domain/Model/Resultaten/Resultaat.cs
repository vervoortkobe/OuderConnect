using Domain.Model.Kinderen;
using Domain.Model.Vakken;

namespace Domain.Model.Resultaten;

/// <summary>
/// Het resultaat (punt op 20) van een kind voor één vak.
/// Elk kind heeft een resultaat voor elk vak.
/// </summary>
public class Resultaat
{
    public int Id { get; set; }

    public int KindId { get; set; }

    public Kind Kind { get; set; } = null!;

    public int VakId { get; set; }

    public Vak Vak { get; set; } = null!;

    public decimal Punt { get; set; } // 0 tot 20
}
