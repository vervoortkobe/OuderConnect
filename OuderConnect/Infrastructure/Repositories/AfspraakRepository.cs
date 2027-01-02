using Application.Interfaces;
using Domain.Model.Afspraken;
using Infrastructure.Contexts;

namespace Infrastructure.Repositories;

public class AfspraakRepository : GenericRepository<Afspraak>, IAfspraakRepository
{
    public AfspraakRepository(OuderConnectContext context)
        : base(context)
    {
    }
}
