using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Kinds;

public class GetByOuderIdQuery : IRequest<IEnumerable<KindDTO>>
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

public class GetByOuderIdQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetByOuderIdQuery, IEnumerable<KindDTO>>
{
    public async Task<IEnumerable<KindDTO>> Handle(GetByOuderIdQuery request, CancellationToken cancellationToken)
    {
        var kinds = await uow.KindRepository.Find(k => k.OuderId == request.OuderId);
        return mapper.Map<IEnumerable<KindDTO>>(kinds);
    }
}
