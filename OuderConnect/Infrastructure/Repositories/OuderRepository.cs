using Application.Interfaces;
using Domain.Model.Ouders;
using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class OuderRepository : GenericRepository<Ouder>, IOuderRepository
{
    public OuderRepository(OuderConnectContext context)
        : base(context)
    {
    }

    public override async Task<IEnumerable<Ouder>> GetAll()
    {
        return await WithIncludes().ToListAsync();
    }

    public override async Task<Ouder?> GetById(int id)
    {
        return await WithIncludes()
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<Ouder?> GetByEmail(string email)
    {
        return await WithIncludes()
            .FirstOrDefaultAsync(o => o.Email.ToLower() == email.ToLower());
    }

    private IQueryable<Ouder> WithIncludes()
    {
        return Context.Ouders
            .Include(o => o.Kinderen)
                .ThenInclude(k => k.Resultaten)
                    .ThenInclude(r => r.Vak);
    }
}
