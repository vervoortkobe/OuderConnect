using Application.Exceptions;
using Application.Interfaces;

namespace Application.CQRS.Afspraken;

internal static class AfspraakHelpers
{
    public static DateTime NormalizeDatumTijd(DateTime datumTijd)
    {
        return new DateTime(datumTijd.Year, datumTijd.Month, datumTijd.Day, datumTijd.Hour, datumTijd.Minute, 0, datumTijd.Kind);
    }

    public static void ValidateModus(string modus)
    {
        if (modus != "Fysiek" && modus != "Online")
        {
            throw new ValidationException("Modus moet 'Fysiek' of 'Online' zijn.");
        }
    }

    public static async Task EnsureNoDoubleBookingAsync(
        IUnitOfWork uow,
        int ouderId,
        DateTime datumTijd,
        int? excludedAfspraakId,
        CancellationToken cancellationToken)
    {
        var afspraken = await uow.AfspraakRepository.Find(a => a.Kind.OuderId == ouderId);

        var conflict = afspraken.FirstOrDefault(a =>
            a.Id != excludedAfspraakId &&
            Math.Abs((a.DatumTijd - datumTijd).TotalMinutes) < 1);

        if (conflict != null)
        {
            throw new ConflictException(
                $"Deze ouder heeft al een afspraak op {conflict.DatumTijd:dd/MM/yyyy HH:mm} bij {conflict.LeerkrachtNaam}. Kies een ander tijdslot.");
        }
    }
}
