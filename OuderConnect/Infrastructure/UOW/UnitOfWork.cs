using Application.Interfaces;
using Infrastructure.Contexts;

namespace Infrastructure.UOW;

public class UnitOfWork(
    OuderConnectContext context,
    IOuderRepository ouderRepository,
    IKindRepository kindRepository,
    ILeerkrachtRepository leerkrachtRepository,
    IVakRepository vakRepository,
    IAfspraakRepository afspraakRepository,
    IResultaatRepository resultaatRepository
) : IUnitOfWork
{
    public IOuderRepository OuderRepository => ouderRepository;
    public IKindRepository KindRepository => kindRepository;
    public ILeerkrachtRepository LeerkrachtRepository => leerkrachtRepository;
    public IVakRepository VakRepository => vakRepository;
    public IAfspraakRepository AfspraakRepository => afspraakRepository;
    public IResultaatRepository ResultaatRepository => resultaatRepository;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
