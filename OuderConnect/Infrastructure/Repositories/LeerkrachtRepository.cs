using Application.Interfaces;
using Domain.Model.Leerkrachten;
using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class LeerkrachtRepository : GenericRepository<Leerkracht>, ILeerkrachtRepository
{
    public LeerkrachtRepository(OuderConnectContext context)
        : base(context)
    {
    }

    public override async Task<IEnumerable<Leerkracht>> GetAll()
    {
        return await Context.Leerkrachten
            .Include(l => l.Vakken)
            .ToListAsync();
    }

    public override async Task<Leerkracht?> GetById(int id)
    {
        return await Context.Leerkrachten
            .Include(l => l.Vakken)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<Leerkracht?> GetByEmail(string email)
    {
        return await Context.Leerkrachten
            .Include(l => l.Vakken)
            .FirstOrDefaultAsync(l => l.Email.ToLower() == email.ToLower());
    }

    public async Task<Leerkracht?> GetByName(string naam)
    {
        return await Context.Leerkrachten
            .Include(l => l.Vakken)
            .FirstOrDefaultAsync(l => l.Naam.ToLower() == naam.ToLower());
    }
}
