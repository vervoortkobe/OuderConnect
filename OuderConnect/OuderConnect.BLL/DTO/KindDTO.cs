using System.ComponentModel.DataAnnotations;

namespace OuderConnect.BLL.DTO
{
    public sealed class KindDTO
    {
        public int Id { get; set; }

        public string Naam { get; set; } = string.Empty;

        public string Klas { get; set; } = string.Empty;

        public int OuderId { get; set; }

        public OuderDTO? Ouder { get; set; }
    }
}