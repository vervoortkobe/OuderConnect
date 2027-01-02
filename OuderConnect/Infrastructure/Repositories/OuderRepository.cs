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
        return await Context.Ouders
            .Include(o => o.Kinderen)
            .ToListAsync();
    }

    public override async Task<Ouder?> GetById(int id)
    {
        return await Context.Ouders
            .Include(o => o.Kinderen)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<Ouder?> GetByEmail(string email)
    {
        return await Context.Ouders
            .Include(o => o.Kinderen)
            .FirstOrDefaultAsync(o => o.Email.ToLower() == email.ToLower());
    }
}
