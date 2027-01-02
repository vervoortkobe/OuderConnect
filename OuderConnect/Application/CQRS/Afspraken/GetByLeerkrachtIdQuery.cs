using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Afspraken;

public class GetByLeerkrachtIdQuery : IRequest<IEnumerable<AfspraakDTO>>
{
    public int LeerkrachtId { get; init; }
}

public class GetByLeerkrachtIdQueryValidator : AbstractValidator<GetByLeerkrachtIdQuery>
{
    public GetByLeerkrachtIdQueryValidator()
    {
        RuleFor(query => query.LeerkrachtId)
            .GreaterThan(0)
            .WithMessage("LeerkrachtId moet groter zijn dan 0.");
    }
}

public class GetByLeerkrachtIdQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetByLeerkrachtIdQuery, IEnumerable<AfspraakDTO>>
{
    public async Task<IEnumerable<AfspraakDTO>> Handle(GetByLeerkrachtIdQuery request, CancellationToken cancellationToken)
    {
        var afspraken = await uow.AfspraakRepository.Find(a => a.LeerkrachtId == request.LeerkrachtId);
        return mapper.Map<IEnumerable<AfspraakDTO>>(afspraken.OrderBy(a => a.DatumTijd));
    }
}
