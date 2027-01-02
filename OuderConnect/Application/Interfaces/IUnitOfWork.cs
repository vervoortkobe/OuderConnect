namespace Application.Interfaces;

public interface IUnitOfWork
{
    IOuderRepository OuderRepository { get; }
    IKindRepository KindRepository { get; }
    ILeerkrachtRepository LeerkrachtRepository { get; }
    IAfspraakRepository AfspraakRepository { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
