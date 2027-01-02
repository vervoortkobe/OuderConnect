using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Afspraken;

public class GetByKindIdQuery : IRequest<IEnumerable<AfspraakDTO>>
{
    public int KindId { get; init; }
}

public class GetByKindIdQueryValidator : AbstractValidator<GetByKindIdQuery>
{
    public GetByKindIdQueryValidator()
    {
        RuleFor(query => query.KindId)
            .GreaterThan(0)
            .WithMessage("KindId moet groter zijn dan 0.");
    }
}

public class GetByKindIdQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetByKindIdQuery, IEnumerable<AfspraakDTO>>
{
    public async Task<IEnumerable<AfspraakDTO>> Handle(GetByKindIdQuery request, CancellationToken cancellationToken)
    {
        var afspraken = await uow.AfspraakRepository.Find(a => a.KindId == request.KindId);
        return mapper.Map<IEnumerable<AfspraakDTO>>(afspraken);
    }
}
