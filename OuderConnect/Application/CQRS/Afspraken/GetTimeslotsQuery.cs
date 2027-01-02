using Application.Interfaces;
using FluentValidation;
using MediatR;
using System.Globalization;

namespace Application.CQRS.Afspraken;

public class GetTimeslotsQuery : IRequest<TimeslotOverzichtDTO?>
{
    public int LeerkrachtId { get; init; }

    public DateOnly Datum { get; init; }
}

public class GetTimeslotsQueryValidator : AbstractValidator<GetTimeslotsQuery>
{
    public GetTimeslotsQueryValidator()
    {
        RuleFor(query => query.LeerkrachtId)
            .GreaterThan(0)
            .WithMessage("LeerkrachtId moet groter zijn dan 0.");

        RuleFor(query => query.Datum)
            .NotEqual(default(DateOnly))
            .WithMessage("Datum is verplicht.");
    }
}

public class GetTimeslotsQueryHandler(IUnitOfWork uow)
    : IRequestHandler<GetTimeslotsQuery, TimeslotOverzichtDTO?>
{
    public async Task<TimeslotOverzichtDTO?> Handle(GetTimeslotsQuery request, CancellationToken cancellationToken)
    {
        var leerkracht = await uow.LeerkrachtRepository.GetById(request.LeerkrachtId);
        if (leerkracht == null)
        {
            return null;
        }

        var dagStart = request.Datum.ToDateTime(TimeOnly.MinValue);
        var dagEind = dagStart.AddDays(1);
        var afspraken = await uow.AfspraakRepository.Find(a =>
            a.LeerkrachtId == request.LeerkrachtId &&
            a.DatumTijd >= dagStart &&
            a.DatumTijd < dagEind);

        var definities = AfspraakHelpers.Timeslots
            .Select(slot => (slot.Start, slot.End, IsPauze: false))
            .Append((AfspraakHelpers.Pauze.Start, AfspraakHelpers.Pauze.End, IsPauze: true))
            .OrderBy(slot => slot.Start)
            .ToList();

        var slots = definities.Select(definitie =>
        {
            var start = request.Datum.ToDateTime(definitie.Start);
            var eind = request.Datum.ToDateTime(definitie.End);
            var bezet = !definitie.IsPauze && afspraken.Any(a => a.DatumTijd >= start && a.DatumTijd < eind);
            var beschikbaar = !definitie.IsPauze && !bezet;
            var status = definitie.IsPauze ? "Pauze" : bezet ? "Bezet" : "Vrij";

            var startTijd = definitie.Start.ToString("HH:mm", CultureInfo.InvariantCulture);
            var eindTijd = definitie.End.ToString("HH:mm", CultureInfo.InvariantCulture);

            return new TimeslotDTO
            {
                StartTijd = startTijd,
                EindTijd = eindTijd,
                Tijdslot = $"{startTijd}-{eindTijd}",
                Bezet = bezet,
                Pauze = definitie.IsPauze,
                Beschikbaar = beschikbaar,
                Status = status
            };
        }).ToList();

        return new TimeslotOverzichtDTO
        {
            LeerkrachtId = leerkracht.Id,
            Datum = request.Datum.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            PauzeStart = AfspraakHelpers.Pauze.Start.ToString("HH:mm", CultureInfo.InvariantCulture),
            PauzeEind = AfspraakHelpers.Pauze.End.ToString("HH:mm", CultureInfo.InvariantCulture),
            Slots = slots
        };
    }
}
