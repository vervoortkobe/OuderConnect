using Application.CQRS.Kinds;

namespace Application.CQRS.Ouders;

public class OuderDTO
{
    public int Id { get; set; }

    public string Naam { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string TelefoonNummer { get; set; } = string.Empty;

    public string Voorkeur { get; set; } = string.Empty; // "Fysiek" or "Online"

    public List<KindDTO>? Kinds { get; set; }
}
