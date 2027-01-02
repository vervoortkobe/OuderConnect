using System.ComponentModel.DataAnnotations;

namespace OuderConnect.BLL.DTO
{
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
        [Range(1, int.MaxValue, ErrorMessage = "KindId moet een geldige kind-id zijn.")]
        public int KindId { get; set; }
    }
}
