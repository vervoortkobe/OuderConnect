namespace Application.Interfaces;

public interface IUnitOfWork
{
    IOuderRepository OuderRepository { get; }
    IKindRepository KindRepository { get; }
    ILeerkrachtRepository LeerkrachtRepository { get; }
    IVakRepository VakRepository { get; }
    IAfspraakRepository AfspraakRepository { get; }
    IResultaatRepository ResultaatRepository { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
