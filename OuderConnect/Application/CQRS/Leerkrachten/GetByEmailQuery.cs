using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Leerkrachten;

public class GetByEmailQuery : IRequest<LeerkrachtDTO?>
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

public class GetByEmailQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetByEmailQuery, LeerkrachtDTO?>
{
    public async Task<LeerkrachtDTO?> Handle(GetByEmailQuery request, CancellationToken cancellationToken)
    {
        var leerkracht = await uow.LeerkrachtRepository.GetByEmail(request.Email.Trim());
        return leerkracht == null ? null : mapper.Map<LeerkrachtDTO>(leerkracht);
    }
}
