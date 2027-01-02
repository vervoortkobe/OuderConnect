using Domain.Model.Vakken;

namespace Domain.Model.Leerkrachten;

/// <summary>
/// Koppeltabel tussen een leerkracht en een vak. Een leerkracht kan meerdere vakken geven.
/// </summary>
public class LeerkrachtVak
{
    public int LeerkrachtId { get; set; }

    public Leerkracht Leerkracht { get; set; } = null!;

    public int VakId { get; set; }

    public Vak Vak { get; set; } = null!;
}
