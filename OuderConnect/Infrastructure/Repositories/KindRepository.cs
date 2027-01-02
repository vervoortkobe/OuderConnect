using Application.Interfaces;
using Domain.Model.Kinderen;
using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class KindRepository : GenericRepository<Kind>, IKindRepository
{
    public KindRepository(OuderConnectContext context)
        : base(context)
    {
    }

    public override async Task<Kind?> GetById(int id)
    {
        return await Context.Kinderen
            .Include(k => k.Ouder)
            .FirstOrDefaultAsync(k => k.Id == id);
    }
}
