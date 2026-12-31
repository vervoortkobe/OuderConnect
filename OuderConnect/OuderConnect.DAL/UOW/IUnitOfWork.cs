using OuderConnect.DAL.Repositories;

namespace OuderConnect.DAL.UOW
{
    public interface IUnitOfWork
    {
        IOuderRepository Ouders { get; }

        IKindRepository Kinds { get; }

        IAfspraakRepository Afspraken { get; }

        Task<int> CommitAsync(CancellationToken cancellationToken = default);
    }
}