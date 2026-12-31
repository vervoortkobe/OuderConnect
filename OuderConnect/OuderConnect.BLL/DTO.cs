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

    public sealed class KindDTO
    {
        public int Id { get; set; }

        public string Naam { get; set; } = string.Empty;

        public string Klas { get; set; } = string.Empty;

        public int OuderId { get; set; }

        public OuderDTO? Ouder { get; set; }
    }

    public sealed class AfspraakDTO
    {
        public int Id { get; set; }

        public int KindId { get; set; }

        public string LeerkrachtNaam { get; set; } = string.Empty;

        public string Onderwerp { get; set; } = string.Empty;

        public DateTime DatumTijd { get; set; }

        public string Modus { get; set; } = string.Empty; // "Fysiek" or "Online"

        public string Locatie { get; set; } = string.Empty; // klaslokaal of Teams URL
    }

    public sealed class CreateOuderRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Naam { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 1)]
        public string TelefoonNummer { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Voorkeur { get; set; } = string.Empty; // "Fysiek" or "Online"
    }

    public sealed class CreateKindRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string Naam { get; set; } = string.Empty;

        [Required]
        [StringLength(10, MinimumLength = 1)]
        public string Klas { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string OuderNaam { get; set; } = string.Empty; // For simplicity, we use name
    }

    public sealed class CreateAfspraakRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string LeerkrachtNaam { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Onderwerp { get; set; } = string.Empty;

        [Required]
        public DateTime DatumTijd { get; set; }

        [Required]
        [StringLength(20)]
        public string Modus { get; set; } = string.Empty; // "Fysiek" or "Online"

        [Required]
        [StringLength(200)]
        public string Locatie { get; set; } = string.Empty; // klaslokaal of Teams URL

        [Required]
        [StringLength(10)]
        public int KindId { get; set; }
    }

    public sealed class UpdateAfspraakRequest
    {
        [StringLength(100)]
        public string? LeerkrachtNaam { get; set; }

        [StringLength(100)]
        public string? Onderwerp { get; set; }

        [StringLength(20)]
        public string? Modus { get; set; }

        [StringLength(200)]
        public string? Locatie { get; set; }
    }
}