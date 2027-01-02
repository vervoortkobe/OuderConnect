using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Ouders;

public class GetByIdQuery : IRequest<OuderDTO?>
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

public class GetByIdQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetByIdQuery, OuderDTO?>
{
    public async Task<OuderDTO?> Handle(GetByIdQuery request, CancellationToken cancellationToken)
    {
        var ouder = await uow.OuderRepository.GetById(request.Id);
        return ouder == null ? null : mapper.Map<OuderDTO>(ouder);
    }
}
