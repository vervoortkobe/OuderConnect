using Application.Interfaces;
using Infrastructure.Contexts;

namespace Infrastructure.UOW;

public class UnitOfWork(
    OuderConnectContext context,
    IOuderRepository ouderRepository,
    IKindRepository kindRepository,
    ILeerkrachtRepository leerkrachtRepository,
    IAfspraakRepository afspraakRepository
) : IUnitOfWork
{
    public IOuderRepository OuderRepository => ouderRepository;
    public IKindRepository KindRepository => kindRepository;
    public ILeerkrachtRepository LeerkrachtRepository => leerkrachtRepository;
    public IAfspraakRepository AfspraakRepository => afspraakRepository;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
