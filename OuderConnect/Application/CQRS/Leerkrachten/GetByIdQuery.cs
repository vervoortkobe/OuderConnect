using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Leerkrachten;

public class GetByIdQuery : IRequest<LeerkrachtDTO?>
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

public class GetByIdQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetByIdQuery, LeerkrachtDTO?>
{
    public async Task<LeerkrachtDTO?> Handle(GetByIdQuery request, CancellationToken cancellationToken)
    {
        var leerkracht = await uow.LeerkrachtRepository.GetById(request.Id);
        return leerkracht == null ? null : mapper.Map<LeerkrachtDTO>(leerkracht);
    }
}
