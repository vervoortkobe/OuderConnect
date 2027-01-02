using Application.Interfaces;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Kinderen;

public class GetByIdQuery : IRequest<KindDTO?>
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

public class GetByIdQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetByIdQuery, KindDTO?>
{
    public async Task<KindDTO?> Handle(GetByIdQuery request, CancellationToken cancellationToken)
    {
        var kind = await uow.KindRepository.GetById(request.Id);
        return kind == null ? null : mapper.Map<KindDTO>(kind);
    }
}
