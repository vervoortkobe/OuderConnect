using System.ComponentModel.DataAnnotations;

namespace OuderConnect.BLL.DTO
{
    public sealed class OuderDTO
    {
        public int Id { get; set; }

        public string Naam { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string TelefoonNummer { get; set; } = string.Empty;

        public string Voorkeur { get; set; } = string.Empty; // "Fysiek" or "Online"

        public List<KindDTO>? Kinds { get; set; }
    }
}