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

        RuleFor(x => x.Afspraak.LeerkrachtNaam)
            .Must(naam => !string.IsNullOrWhiteSpace(naam))
            .WithMessage("LeerkrachtNaam mag niet leeg zijn.")
            .MaximumLength(100)
            .WithMessage("LeerkrachtNaam mag maximaal 100 tekens bevatten.");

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

        var kind = await uow.KindRepository.GetById(request.Afspraak.KindId)
            ?? throw new RelationNotFoundException($"Kind with id {request.Afspraak.KindId} was not found.");

        var datumTijd = AfspraakHelpers.NormalizeDatumTijd(request.Afspraak.DatumTijd);

        // Een ouder mag op hetzelfde moment niet twee afspraken hebben (ook niet voor verschillende kinderen).
        await AfspraakHelpers.EnsureNoDoubleBookingAsync(
            uow, kind.OuderId, datumTijd, null, cancellationToken);

        var afspraak = new Afspraak
        {
            LeerkrachtNaam = request.Afspraak.LeerkrachtNaam.Trim(),
            Onderwerp = request.Afspraak.Onderwerp.Trim(),
            DatumTijd = datumTijd,
            Modus = request.Afspraak.Modus,
            Locatie = request.Afspraak.Locatie.Trim(),
            KindId = kind.Id
        };

        await uow.AfspraakRepository.Create(afspraak);
        await uow.SaveChangesAsync(cancellationToken);

        return mapper.Map<AfspraakDTO>(afspraak);
    }
}
