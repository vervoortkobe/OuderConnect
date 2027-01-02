using Application.Exceptions;
using Application.Interfaces;
using FluentValidation;
using MediatR;

namespace Application.CQRS.Kinderen;

public class DeleteCommand : IRequest<bool>
{
    public int Id { get; init; }
}

public class DeleteCommandValidator : AbstractValidator<DeleteCommand>
{
    public DeleteCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0)
            .WithMessage("Id moet groter zijn dan 0.");
    }
}

public class DeleteCommandHandler(IUnitOfWork uow) : IRequestHandler<DeleteCommand, bool>
{
    public async Task<bool> Handle(DeleteCommand request, CancellationToken cancellationToken)
    {
        _ = await uow.KindRepository.GetById(request.Id)
            ?? throw new RelationNotFoundException($"Kind with id {request.Id} was not found.");

        await uow.KindRepository.Delete(request.Id);
        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}
