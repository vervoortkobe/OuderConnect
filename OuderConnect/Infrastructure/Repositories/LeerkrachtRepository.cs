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

    public async Task<Leerkracht?> GetByEmail(string email)
    {
        return await Context.Leerkrachten
            .FirstOrDefaultAsync(l => l.Email.ToLower() == email.ToLower());
    }

    public async Task<Leerkracht?> GetByName(string naam)
    {
        return await Context.Leerkrachten
            .FirstOrDefaultAsync(l => l.Naam.ToLower() == naam.ToLower());
    }
}
