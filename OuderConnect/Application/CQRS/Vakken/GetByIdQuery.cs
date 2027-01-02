using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Vakken;

public class GetByIdQuery : IRequest<VakDTO?>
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

public class GetByIdQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetByIdQuery, VakDTO?>
{
    public async Task<VakDTO?> Handle(GetByIdQuery request, CancellationToken cancellationToken)
    {
        var vak = await uow.VakRepository.GetById(request.Id);
        return vak == null ? null : mapper.Map<VakDTO>(vak);
    }
}
