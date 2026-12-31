using OuderConnect.DAL.Contexts;
using OuderConnect.DAL.Repositories;

namespace OuderConnect.DAL.UOW
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly OuderConnectContext _context;

        public UnitOfWork(OuderConnectContext context,
            IOuderRepository ouders,
            IKindRepository kinds,
            IAfspraakRepository afspraken)
        {
            _context = context;
            Ouders = ouders;
            Kinds = kinds;
            Afspraken = afspraken;
        }

        public IOuderRepository Ouders { get; }

        public IKindRepository Kinds { get; }

        public IAfspraakRepository Afspraken { get; }

        public Task<int> CommitAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }
    }
}