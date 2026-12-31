namespace OuderConnect.DAL
{
    public class Ouder
    {
        public int Id { get; set; }

        public string Naam { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string TelefoonNummer { get; set; } = string.Empty;

        public string Voorkeur { get; set; } = string.Empty; // "Fysiek" or "Online"

        public ICollection<Kind> Kinds { get; set; } = new List<Kind>();
    }
}