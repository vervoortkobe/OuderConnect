using Application.Exceptions;
using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Afspraken;

public class UpdateCommand : IRequest<AfspraakDTO>
{
    public int Id { get; init; }
    public required UpdateAfspraakDTO Afspraak { get; init; }
}

public class UpdateCommandValidator : AbstractValidator<UpdateCommand>
{
    public UpdateCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Id moet groter zijn dan 0.");

        RuleFor(x => x.Afspraak)
            .NotNull()
            .WithMessage("Afspraak mag niet leeg zijn.");

        RuleFor(x => x.Afspraak.LeerkrachtId)
            .GreaterThan(0)
            .WithMessage("LeerkrachtId moet een geldige leerkracht-id zijn.")
            .When(x => x.Afspraak?.LeerkrachtId.HasValue == true);

        RuleFor(x => x.Afspraak.LeerkrachtNaam)
            .MaximumLength(100)
            .WithMessage("LeerkrachtNaam mag maximaal 100 tekens bevatten.")
            .When(x => x.Afspraak?.LeerkrachtNaam != null);

        RuleFor(x => x.Afspraak.VakId)
            .GreaterThan(0)
            .WithMessage("VakId moet een geldige vak-id zijn.")
            .When(x => x.Afspraak?.VakId.HasValue == true);

        RuleFor(x => x.Afspraak.VakNaam)
            .MaximumLength(100)
            .WithMessage("VakNaam mag maximaal 100 tekens bevatten.")
            .When(x => x.Afspraak?.VakNaam != null);

        RuleFor(x => x.Afspraak.Onderwerp)
            .MaximumLength(100)
            .WithMessage("Onderwerp mag maximaal 100 tekens bevatten.")
            .When(x => x.Afspraak?.Onderwerp != null);

        RuleFor(x => x.Afspraak.Modus)
            .Must(modus => modus is "Fysiek" or "Online")
            .WithMessage("Modus moet 'Fysiek' of 'Online' zijn.")
            .When(x => x.Afspraak?.Modus != null);

        RuleFor(x => x.Afspraak.Locatie)
            .MaximumLength(200)
            .WithMessage("Locatie mag maximaal 200 tekens bevatten.")
            .When(x => x.Afspraak?.Locatie != null);

        RuleFor(x => x.Afspraak.KindId)
            .GreaterThan(0)
            .WithMessage("KindId moet een geldige kind-id zijn.")
            .When(x => x.Afspraak?.KindId.HasValue == true);
    }
}

public class UpdateCommandHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<UpdateCommand, AfspraakDTO>
{
    public async Task<AfspraakDTO> Handle(UpdateCommand request, CancellationToken cancellationToken)
    {
        var afspraak = await uow.AfspraakRepository.GetById(request.Id)
            ?? throw new RelationNotFoundException($"Afspraak with id {request.Id} was not found.");

        var update = request.Afspraak;

        if (update.Modus != null)
        {
            AfspraakHelpers.ValidateModus(update.Modus);
            afspraak.Modus = update.Modus;
        }

        if (update.Onderwerp != null)
            afspraak.Onderwerp = update.Onderwerp.Trim();
        if (update.Locatie != null)
            afspraak.Locatie = update.Locatie.Trim();

        if ((update.LeerkrachtId.HasValue && update.LeerkrachtId.Value > 0) ||
            !string.IsNullOrWhiteSpace(update.LeerkrachtNaam))
        {
            var leerkracht = await AfspraakHelpers.ResolveLeerkrachtAsync(
                uow, update.LeerkrachtId, update.LeerkrachtNaam);
            afspraak.LeerkrachtId = leerkracht.Id;
            afspraak.Leerkracht = leerkracht;
        }

        if ((update.VakId.HasValue && update.VakId.Value > 0) ||
            !string.IsNullOrWhiteSpace(update.VakNaam))
        {
            var vak = await AfspraakHelpers.ResolveVakAsync(
                uow, update.VakId, update.VakNaam);
            afspraak.VakId = vak.Id;
            afspraak.Vak = vak;
        }

        var leerkrachtVoorValidatie = afspraak.Leerkracht
            ?? await uow.LeerkrachtRepository.GetById(afspraak.LeerkrachtId)
            ?? throw new RelationNotFoundException($"Leerkracht with id {afspraak.LeerkrachtId} was not found.");

        var vakVoorValidatie = afspraak.Vak
            ?? await uow.VakRepository.GetById(afspraak.VakId)
            ?? throw new RelationNotFoundException($"Vak with id {afspraak.VakId} was not found.");

        AfspraakHelpers.EnsureLeerkrachtGeeftVak(leerkrachtVoorValidatie, vakVoorValidatie);

        if (update.DatumTijd.HasValue)
            afspraak.DatumTijd = AfspraakHelpers.NormalizeDatumTijd(update.DatumTijd.Value);

        AfspraakHelpers.ValidateDatumTijd(afspraak.DatumTijd);

        if (update.KindId.HasValue && update.KindId.Value != afspraak.KindId)
        {
            var newKind = await uow.KindRepository.GetById(update.KindId.Value)
                ?? throw new RelationNotFoundException($"Kind with id {update.KindId.Value} was not found.");
            afspraak.KindId = newKind.Id;
            afspraak.Kind = newKind;
        }

        var kind = afspraak.Kind ?? await uow.KindRepository.GetById(afspraak.KindId)
            ?? throw new RelationNotFoundException($"Kind with id {afspraak.KindId} was not found.");

        await AfspraakHelpers.EnsureNoDoubleBookingAsync(
            uow, kind.OuderId, afspraak.LeerkrachtId, afspraak.DatumTijd, afspraak.Id, cancellationToken);

        await uow.AfspraakRepository.Update(afspraak);
        await uow.SaveChangesAsync(cancellationToken);

        return mapper.Map<AfspraakDTO>(afspraak);
    }
}
