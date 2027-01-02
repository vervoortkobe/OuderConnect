namespace CardsBot.Core
{
    /// <summary>
    /// Belgische lokale tijd (Europe/Brussels): UTC+1 in de winter en UTC+2 in de zomer.
    /// </summary>
    public static class BelgianTime
    {
        public const string DisplayDateFormat = "dd/MM/yyyy";
        public const string DisplayTimeFormat = "HH:mm";
        public const string DisplayDateTimeFormat = "dd/MM/yyyy HH:mm";

        private static readonly TimeZoneInfo Zone = ResolveZone();

        public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zone);

        private static TimeZoneInfo ResolveZone()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("Europe/Brussels");
            }
            catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
            {
                return TimeZoneInfo.FindSystemTimeZoneById("Central Europe Standard Time");
            }
        }
    }
}
