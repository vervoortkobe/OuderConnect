using Application.Exceptions;
using Application.Interfaces;
using Domain.Model.Leerkrachten;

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

    public static async Task<Leerkracht> ResolveLeerkrachtAsync(
        IUnitOfWork uow,
        int? leerkrachtId,
        string? leerkrachtNaam)
    {
        if (leerkrachtId.HasValue && leerkrachtId.Value > 0)
        {
            return await uow.LeerkrachtRepository.GetById(leerkrachtId.Value)
                ?? throw new RelationNotFoundException($"Leerkracht met id {leerkrachtId.Value} werd niet gevonden.");
        }

        if (!string.IsNullOrWhiteSpace(leerkrachtNaam))
        {
            var naam = leerkrachtNaam.Trim();
            return await uow.LeerkrachtRepository.GetByName(naam)
                ?? throw new RelationNotFoundException(
                    $"Leerkracht '{naam}' werd niet gevonden. Vraag eerst de beschikbare leerkrachten op.");
        }

        throw new ValidationException("Kies een leerkracht via leerkrachtId of leerkrachtNaam.");
    }

    public static async Task EnsureNoDoubleBookingAsync(
        IUnitOfWork uow,
        int ouderId,
        int leerkrachtId,
        DateTime datumTijd,
        int? excludedAfspraakId,
        CancellationToken cancellationToken)
    {
        // Een ouder mag op hetzelfde moment niet twee afspraken hebben (ook niet voor verschillende kinderen).
        var ouderAfspraken = await uow.AfspraakRepository.Find(a => a.Kind.OuderId == ouderId);

        var ouderConflict = ouderAfspraken.FirstOrDefault(a =>
            a.Id != excludedAfspraakId &&
            Math.Abs((a.DatumTijd - datumTijd).TotalMinutes) < 1);

        if (ouderConflict != null)
        {
            throw new ConflictException(
                $"Deze ouder heeft al een afspraak op {ouderConflict.DatumTijd:dd/MM/yyyy HH:mm} bij {ouderConflict.Leerkracht?.Naam ?? "een leerkracht"}. Kies een ander tijdslot.");
        }

        // Een leerkracht kan op hetzelfde moment ook maar één oudercontact-afspraak hebben.
        var leerkrachtAfspraken = await uow.AfspraakRepository.Find(a => a.LeerkrachtId == leerkrachtId);

        var leerkrachtConflict = leerkrachtAfspraken.FirstOrDefault(a =>
            a.Id != excludedAfspraakId &&
            Math.Abs((a.DatumTijd - datumTijd).TotalMinutes) < 1);

        if (leerkrachtConflict != null)
        {
            throw new ConflictException(
                $"Deze leerkracht heeft al een afspraak op {leerkrachtConflict.DatumTijd:dd/MM/yyyy HH:mm}. Kies een ander tijdslot.");
        }
    }
}
