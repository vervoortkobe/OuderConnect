using Application.Exceptions;
using Application.Interfaces;
using AutoMapper;
using Domain.Model.Kinderen;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Kinderen;

public class AddCommand : IRequest<KindDTO>
{
    public required KindDTO Kind { get; init; }
}

public class AddCommandValidator : AbstractValidator<AddCommand>
{
    public AddCommandValidator()
    {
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

public class AddCommandHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<AddCommand, KindDTO>
{
    public async Task<KindDTO> Handle(AddCommand request, CancellationToken cancellationToken)
    {
        _ = await uow.OuderRepository.GetById(request.Kind.OuderId)
            ?? throw new RelationNotFoundException($"Ouder with id {request.Kind.OuderId} was not found.");

        var kind = new Kind
        {
            Naam = request.Kind.Naam.Trim(),
            Klas = request.Kind.Klas.Trim(),
            OuderId = request.Kind.OuderId
        };

        await uow.KindRepository.Create(kind);
        await uow.SaveChangesAsync(cancellationToken);

        return mapper.Map<KindDTO>(kind);
    }
}
