using Application.Interfaces;
using Domain.Model.Kinds;
using Infrastructure.Contexts;

namespace Infrastructure.Repositories;

public class KindRepository : GenericRepository<Kind>, IKindRepository
{
    public KindRepository(OuderConnectContext context)
        : base(context)
    {
    }
}
