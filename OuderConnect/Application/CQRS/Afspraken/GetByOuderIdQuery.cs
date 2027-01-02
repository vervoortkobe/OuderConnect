using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Afspraken;

public class GetByOuderIdQuery : IRequest<IEnumerable<AfspraakDTO>>
{
    public int OuderId { get; init; }
}

public class GetByOuderIdQueryValidator : AbstractValidator<GetByOuderIdQuery>
{
    public GetByOuderIdQueryValidator()
    {
        RuleFor(query => query.OuderId)
            .GreaterThan(0)
            .WithMessage("OuderId moet groter zijn dan 0.");
    }
}

public class GetByOuderIdQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetByOuderIdQuery, IEnumerable<AfspraakDTO>>
{
    public async Task<IEnumerable<AfspraakDTO>> Handle(GetByOuderIdQuery request, CancellationToken cancellationToken)
    {
        var afspraken = await uow.AfspraakRepository.Find(a => a.Kind.OuderId == request.OuderId);
        return mapper.Map<IEnumerable<AfspraakDTO>>(afspraken);
    }
}
