using Application.Exceptions;
using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Kinderen;

public class UpdateCommand : IRequest<KindDTO>
{
    public int Id { get; init; }
    public required KindDTO Kind { get; init; }
}

public class UpdateCommandValidator : AbstractValidator<UpdateCommand>
{
    public UpdateCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Id moet groter zijn dan 0.");

        RuleFor(x => x.Kind)
            .NotNull()
            .WithMessage("Kind mag niet leeg zijn.");

        RuleFor(x => x.Kind.Naam)
            .Must(naam => !string.IsNullOrWhiteSpace(naam))
            .WithMessage("De naam mag niet leeg zijn.")
            .MaximumLength(50)
            .WithMessage("Naam mag maximaal 50 tekens bevatten.");

        RuleFor(x => x.Kind.Klas)
            .Must(klas => !string.IsNullOrWhiteSpace(klas))
            .WithMessage("Klas mag niet leeg zijn.")
            .MaximumLength(10)
            .WithMessage("Klas mag maximaal 10 tekens bevatten.");

        RuleFor(x => x.Kind.OuderId)
            .GreaterThan(0)
            .WithMessage("OuderId moet een geldige ouder-id zijn.");
    }
}

public class UpdateCommandHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<UpdateCommand, KindDTO>
{
    public async Task<KindDTO> Handle(UpdateCommand request, CancellationToken cancellationToken)
    {
        var kind = await uow.KindRepository.GetById(request.Id)
            ?? throw new RelationNotFoundException($"Kind with id {request.Id} was not found.");

        _ = await uow.OuderRepository.GetById(request.Kind.OuderId)
            ?? throw new RelationNotFoundException($"Ouder with id {request.Kind.OuderId} was not found.");

        kind.Naam = request.Kind.Naam.Trim();
        kind.Klas = request.Kind.Klas.Trim();
        kind.OuderId = request.Kind.OuderId;

        await uow.KindRepository.Update(kind);
        await uow.SaveChangesAsync(cancellationToken);

        return mapper.Map<KindDTO>(kind);
    }
}
