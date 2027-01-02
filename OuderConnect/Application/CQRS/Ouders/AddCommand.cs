using Application.Exceptions;
using Application.Interfaces;
using AutoMapper;
using Domain.Model.Ouders;
using FluentValidation;
using MediatR;
using ValidationException = Application.Exceptions.ValidationException;

namespace Application.CQRS.Ouders;

public class AddCommand : IRequest<OuderDTO>
{
    public required OuderDTO Ouder { get; init; }
}

public class AddCommandValidator : AbstractValidator<AddCommand>
{
    public AddCommandValidator()
    {
        RuleFor(x => x.Ouder)
            .NotNull()
            .WithMessage("Ouder mag niet leeg zijn.");

        RuleFor(x => x.Ouder.Naam)
            .Must(naam => !string.IsNullOrWhiteSpace(naam))
            .WithMessage("De naam mag niet leeg zijn.")
            .MaximumLength(100)
            .WithMessage("Naam mag maximaal 100 tekens bevatten.");

        RuleFor(x => x.Ouder.Email)
            .Must(email => !string.IsNullOrWhiteSpace(email) && email.Trim().Contains('@'))
            .WithMessage("Ongeldig e-mailadres.")
            .MaximumLength(100)
            .WithMessage("E-mailadres mag maximaal 100 tekens bevatten.");

        RuleFor(x => x.Ouder.TelefoonNummer)
            .Must(telefoonNummer => !string.IsNullOrWhiteSpace(telefoonNummer))
            .WithMessage("Telefoonnummer mag niet leeg zijn.")
            .MaximumLength(20)
            .WithMessage("Telefoonnummer mag maximaal 20 tekens bevatten.");

        RuleFor(x => x.Ouder.Voorkeur)
            .Must(voorkeur => voorkeur is "Fysiek" or "Online")
            .WithMessage("Voorkeur moet 'Fysiek' of 'Online' zijn.");
    }
}

public class AddCommandHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<AddCommand, OuderDTO>
{
    public async Task<OuderDTO> Handle(AddCommand request, CancellationToken cancellationToken)
    {
        var naam = NormalizeName(request.Ouder.Naam);
        var email = NormalizeEmail(request.Ouder.Email);

        var existing = await uow.OuderRepository.Find(o => o.Email.ToLower() == email.ToLower());
        if (existing.Any())
        {
            throw new ConflictException($"Er bestaat al een ouder met e-mailadres '{email}'.");
        }

        var ouder = new Ouder
        {
            Naam = naam,
            Email = email,
            TelefoonNummer = request.Ouder.TelefoonNummer.Trim(),
            Voorkeur = request.Ouder.Voorkeur
        };

        await uow.OuderRepository.Create(ouder);
        await uow.SaveChangesAsync(cancellationToken);

        return mapper.Map<OuderDTO>(ouder);
    }

    private static string NormalizeName(string? name)
    {
        var normalized = string.Join(' ', (name ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

        if (normalized.Length == 0)
        {
            throw new ValidationException("De naam mag niet leeg zijn.");
        }

        return normalized;
    }

    private static string NormalizeEmail(string? email)
    {
        var normalized = (email ?? string.Empty).Trim();

        if (normalized.Length == 0 || !normalized.Contains('@'))
        {
            throw new ValidationException("Ongeldig e-mailadres.");
        }

        return normalized;
    }
}
