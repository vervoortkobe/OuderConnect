using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Resultaten;

public class GetByKindQuery : IRequest<IEnumerable<ResultaatDTO>>
{
    public int KindId { get; init; }
}

public class GetByKindQueryValidator : AbstractValidator<GetByKindQuery>
{
    public GetByKindQueryValidator()
    {
        RuleFor(query => query.KindId)
            .GreaterThan(0)
            .WithMessage("KindId moet groter zijn dan 0.");
    }
}

public class GetByKindQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetByKindQuery, IEnumerable<ResultaatDTO>>
{
    public async Task<IEnumerable<ResultaatDTO>> Handle(GetByKindQuery request, CancellationToken cancellationToken)
    {
        var resultaten = await uow.ResultaatRepository.Find(r => r.KindId == request.KindId);
        return mapper.Map<IEnumerable<ResultaatDTO>>(resultaten);
    }
}
