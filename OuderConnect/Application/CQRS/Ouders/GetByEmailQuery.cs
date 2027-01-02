using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Ouders;

public class GetByEmailQuery : IRequest<OuderDTO?>
{
    public string Email { get; init; } = string.Empty;
}

public class GetByEmailQueryValidator : AbstractValidator<GetByEmailQuery>
{
    public GetByEmailQueryValidator()
    {
        RuleFor(query => query.Email)
            .Must(email => !string.IsNullOrWhiteSpace(email))
            .WithMessage("E-mailadres mag niet leeg zijn.");
    }
}

public class GetByEmailQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetByEmailQuery, OuderDTO?>
{
    public async Task<OuderDTO?> Handle(GetByEmailQuery request, CancellationToken cancellationToken)
    {
        var ouder = await uow.OuderRepository.GetByEmail(request.Email.Trim());
        return ouder == null ? null : mapper.Map<OuderDTO>(ouder);
    }
}
