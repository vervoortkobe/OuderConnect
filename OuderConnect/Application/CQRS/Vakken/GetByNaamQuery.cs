using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Vakken;

public class GetByNaamQuery : IRequest<VakDTO?>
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

public class GetByNaamQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetByNaamQuery, VakDTO?>
{
    public async Task<VakDTO?> Handle(GetByNaamQuery request, CancellationToken cancellationToken)
    {
        var vak = await uow.VakRepository.GetByName(request.Naam.Trim());
        return vak == null ? null : mapper.Map<VakDTO>(vak);
    }
}
