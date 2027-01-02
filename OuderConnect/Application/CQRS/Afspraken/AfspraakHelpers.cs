using Application.Exceptions;
using Application.Interfaces;
using Domain.Model.Leerkrachten;
using Domain.Model.Vakken;
using System.Globalization;

namespace Application.CQRS.Afspraken;

internal static class AfspraakHelpers
{
    // Pauze tussen de twee blokken van het oudercontact.
    public static readonly (TimeOnly Start, TimeOnly End) Pauze = (new TimeOnly(19, 20), new TimeOnly(19, 40));

    // Boekbare tijdsloten voor oudercontact: blokken van 20 minuten, zonder de pauze van 19:20 tot 19:40.
    public static readonly IReadOnlyList<(TimeOnly Start, TimeOnly End)> Timeslots =
    [
        (new TimeOnly(17, 40), new TimeOnly(18, 0)),
        (new TimeOnly(18, 0), new TimeOnly(18, 20)),
        (new TimeOnly(18, 20), new TimeOnly(18, 40)),
        (new TimeOnly(18, 40), new TimeOnly(19, 0)),
        (new TimeOnly(19, 0), new TimeOnly(19, 20)),
        (new TimeOnly(19, 40), new TimeOnly(20, 0)),
        (new TimeOnly(20, 0), new TimeOnly(20, 20)),
        (new TimeOnly(20, 20), new TimeOnly(20, 40)),
        (new TimeOnly(20, 40), new TimeOnly(21, 0)),
        (new TimeOnly(21, 0), new TimeOnly(21, 20))
    ];

    public static DateTime NormalizeDatumTijd(DateTime datumTijd)
    {
        return new DateTime(datumTijd.Year, datumTijd.Month, datumTijd.Day, datumTijd.Hour, datumTijd.Minute, 0, datumTijd.Kind);
    }

    public static void ValidateDatumTijd(DateTime datumTijd)
    {
        var tijd = TimeOnly.FromDateTime(datumTijd);

        if (datumTijd.Second != 0 || !Timeslots.Any(slot => slot.Start == tijd))
        {
            throw new ValidationException(
                "Kies een geldig tijdslot tussen 17:40 en 21:20 in blokken van 20 minuten (pauze van 19:20 tot 19:40).");
        }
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

    public static async Task<Vak> ResolveVakAsync(
        IUnitOfWork uow,
        int? vakId,
        string? vakNaam)
    {
        if (vakId.HasValue && vakId.Value > 0)
        {
            return await uow.VakRepository.GetById(vakId.Value)
                ?? throw new RelationNotFoundException($"Vak met id {vakId.Value} werd niet gevonden.");
        }

        if (!string.IsNullOrWhiteSpace(vakNaam))
        {
            var naam = vakNaam.Trim();
            return await uow.VakRepository.GetByName(naam)
                ?? throw new RelationNotFoundException(
                    $"Vak '{naam}' werd niet gevonden. Vraag eerst de beschikbare vakken op.");
        }

        throw new ValidationException("Kies een vak via vakId of vakNaam.");
    }

    public static void EnsureLeerkrachtGeeftVak(Leerkracht leerkracht, Vak vak)
    {
        if (!leerkracht.Vakken.Any(v => v.Id == vak.Id))
        {
            throw new ValidationException(
                $"Leerkracht '{leerkracht.Naam}' geeft geen les in het vak '{vak.Naam}'. Kies een leerkracht die dit vak geeft.");
        }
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
            var conflictDatum = ouderConflict.DatumTijd.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            throw new ConflictException(
                $"Deze ouder heeft al een afspraak op {conflictDatum} bij {ouderConflict.Leerkracht?.Naam ?? "een leerkracht"}. Kies een ander tijdslot.");
        }

        // Een leerkracht kan op hetzelfde moment ook maar één afspraak hebben.
        var leerkrachtAfspraken = await uow.AfspraakRepository.Find(a => a.LeerkrachtId == leerkrachtId);

        var leerkrachtConflict = leerkrachtAfspraken.FirstOrDefault(a =>
            a.Id != excludedAfspraakId &&
            Math.Abs((a.DatumTijd - datumTijd).TotalMinutes) < 1);

        if (leerkrachtConflict != null)
        {
            var conflictDatum = leerkrachtConflict.DatumTijd.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            throw new ConflictException(
                $"Deze leerkracht heeft al een afspraak op {conflictDatum}. Kies een ander tijdslot.");
        }
    }
}
