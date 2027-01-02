using Application.Interfaces;
using Domain.Model.Vakken;
using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class VakRepository : GenericRepository<Vak>, IVakRepository
{
    public VakRepository(OuderConnectContext context)
        : base(context)
    {
    }

    public async Task<Vak?> GetByName(string naam)
    {
        return await Context.Vakken
            .FirstOrDefaultAsync(v => v.Naam.ToLower() == naam.ToLower());
    }
}
