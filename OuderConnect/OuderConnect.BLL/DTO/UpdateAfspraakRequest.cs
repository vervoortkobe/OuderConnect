using System.ComponentModel.DataAnnotations;

namespace OuderConnect.BLL.DTO
{
    public sealed class UpdateAfspraakRequest
    {
        [StringLength(100)]
        public string? LeerkrachtNaam { get; set; }

        [StringLength(100)]
        public string? Onderwerp { get; set; }

        public DateTime? DatumTijd { get; set; }

        [StringLength(20)]
        public string? Modus { get; set; }

        [StringLength(200)]
        public string? Locatie { get; set; }

        [Range(1, int.MaxValue)]
        public int? KindId { get; set; }
    }
}
