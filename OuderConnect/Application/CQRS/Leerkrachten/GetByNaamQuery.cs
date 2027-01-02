using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Leerkrachten;

public class GetByNaamQuery : IRequest<LeerkrachtDTO?>
{
    public string Naam { get; init; } = string.Empty;
}

public class GetByNaamQueryValidator : AbstractValidator<GetByNaamQuery>
{
    public GetByNaamQueryValidator()
    {
        RuleFor(query => query.Naam)
            .Must(naam => !string.IsNullOrWhiteSpace(naam))
            .WithMessage("Naam mag niet leeg zijn.");
    }
}

public class GetByNaamQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetByNaamQuery, LeerkrachtDTO?>
{
    public async Task<LeerkrachtDTO?> Handle(GetByNaamQuery request, CancellationToken cancellationToken)
    {
        var leerkracht = await uow.LeerkrachtRepository.GetByName(request.Naam.Trim());
        return leerkracht == null ? null : mapper.Map<LeerkrachtDTO>(leerkracht);
    }
}
