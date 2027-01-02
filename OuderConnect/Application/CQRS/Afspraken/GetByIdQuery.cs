using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Afspraken;

public class GetByIdQuery : IRequest<AfspraakDTO?>
{
    public int Id { get; init; }
}

public class GetByIdQueryValidator : AbstractValidator<GetByIdQuery>
{
    public GetByIdQueryValidator()
    {
        RuleFor(query => query.Id)
            .GreaterThan(0)
            .WithMessage("Id moet groter zijn dan 0.");
    }
}

public class GetByIdQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetByIdQuery, AfspraakDTO?>
{
    public async Task<AfspraakDTO?> Handle(GetByIdQuery request, CancellationToken cancellationToken)
    {
        var afspraak = await uow.AfspraakRepository.GetById(request.Id);
        return afspraak == null ? null : mapper.Map<AfspraakDTO>(afspraak);
    }
}
