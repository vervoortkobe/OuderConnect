namespace CardsBot.API.CoreResponses
{
    public class AppointmentBookedResponse
    {
        public string LeerkrachtNaam { get; set; } = string.Empty;
        public string Onderwerp { get; set; } = string.Empty;
        public string DatumTijd { get; set; } = string.Empty;
        public string Modus { get; set; } = string.Empty;
        public string Locatie { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public string Question { get; set; } = string.Empty;
    }
}