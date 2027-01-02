using Application.Exceptions;
using Application.Interfaces;
using AutoMapper;
using Domain.Model.Afspraken;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Afspraken;

public class AddCommand : IRequest<AfspraakDTO>
{
    public required AfspraakDTO Afspraak { get; init; }
}

public class AddCommandValidator : AbstractValidator<AddCommand>
{
    public AddCommandValidator()
    {
        RuleFor(x => x.Afspraak)
            .NotNull()
            .WithMessage("Afspraak mag niet leeg zijn.");

        RuleFor(x => x.Afspraak)
            .Must(afspraak => afspraak.LeerkrachtId > 0 || !string.IsNullOrWhiteSpace(afspraak.LeerkrachtNaam))
            .WithMessage("Kies een leerkracht via leerkrachtId of leerkrachtNaam.");

        RuleFor(x => x.Afspraak.LeerkrachtNaam)
            .MaximumLength(100)
            .WithMessage("LeerkrachtNaam mag maximaal 100 tekens bevatten.")
            .When(x => x.Afspraak?.LeerkrachtNaam != null);

        RuleFor(x => x.Afspraak)
            .Must(afspraak => afspraak.VakId > 0 || !string.IsNullOrWhiteSpace(afspraak.VakNaam))
            .WithMessage("Kies een vak via vakId of vakNaam.");

        RuleFor(x => x.Afspraak.VakNaam)
            .MaximumLength(100)
            .WithMessage("VakNaam mag maximaal 100 tekens bevatten.")
            .When(x => x.Afspraak?.VakNaam != null);

        RuleFor(x => x.Afspraak.Onderwerp)
            .Must(onderwerp => !string.IsNullOrWhiteSpace(onderwerp))
            .WithMessage("Onderwerp mag niet leeg zijn.")
            .MaximumLength(100)
            .WithMessage("Onderwerp mag maximaal 100 tekens bevatten.");

        RuleFor(x => x.Afspraak.DatumTijd)
            .Must(datumTijd => datumTijd != default)
            .WithMessage("DatumTijd is verplicht.");

        RuleFor(x => x.Afspraak.Modus)
            .Must(modus => modus is "Fysiek" or "Online")
            .WithMessage("Modus moet 'Fysiek' of 'Online' zijn.");

        RuleFor(x => x.Afspraak.Locatie)
            .Must(locatie => !string.IsNullOrWhiteSpace(locatie))
            .WithMessage("Locatie mag niet leeg zijn.")
            .MaximumLength(200)
            .WithMessage("Locatie mag maximaal 200 tekens bevatten.");

        RuleFor(x => x.Afspraak.KindId)
            .GreaterThan(0)
            .WithMessage("KindId moet een geldige kind-id zijn.");
    }
}

public class AddCommandHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<AddCommand, AfspraakDTO>
{
    public async Task<AfspraakDTO> Handle(AddCommand request, CancellationToken cancellationToken)
    {
        AfspraakHelpers.ValidateModus(request.Afspraak.Modus);

        var leerkracht = await AfspraakHelpers.ResolveLeerkrachtAsync(
            uow, request.Afspraak.LeerkrachtId, request.Afspraak.LeerkrachtNaam);

        var vak = await AfspraakHelpers.ResolveVakAsync(
            uow, request.Afspraak.VakId, request.Afspraak.VakNaam);

        AfspraakHelpers.EnsureLeerkrachtGeeftVak(leerkracht, vak);

        var kind = await uow.KindRepository.GetById(request.Afspraak.KindId)
            ?? throw new RelationNotFoundException($"Kind with id {request.Afspraak.KindId} was not found.");

        var datumTijd = AfspraakHelpers.NormalizeDatumTijd(request.Afspraak.DatumTijd);
        AfspraakHelpers.ValidateDatumTijd(datumTijd);

        await AfspraakHelpers.EnsureNoDoubleBookingAsync(
            uow, kind.OuderId, leerkracht.Id, datumTijd, null, cancellationToken);

        var afspraak = new Afspraak
        {
            KindId = kind.Id,
            Kind = kind,
            LeerkrachtId = leerkracht.Id,
            Leerkracht = leerkracht,
            VakId = vak.Id,
            Vak = vak,
            Onderwerp = request.Afspraak.Onderwerp.Trim(),
            DatumTijd = datumTijd,
            Modus = request.Afspraak.Modus,
            Locatie = request.Afspraak.Locatie.Trim()
        };

        await uow.AfspraakRepository.Create(afspraak);
        await uow.SaveChangesAsync(cancellationToken);

        return mapper.Map<AfspraakDTO>(afspraak);
    }
}
