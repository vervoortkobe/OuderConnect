using System.Linq.Expressions;
using Application.Interfaces;
using Domain.Model.Afspraken;
using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AfspraakRepository : GenericRepository<Afspraak>, IAfspraakRepository
{
    public AfspraakRepository(OuderConnectContext context)
        : base(context)
    {
    }

    public override async Task<IEnumerable<Afspraak>> GetAll()
    {
        return await WithIncludes()
            .OrderBy(a => a.DatumTijd)
            .ToListAsync();
    }

    public override async Task<Afspraak?> GetById(int id)
    {
        return await WithIncludes()
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public override async Task<IEnumerable<Afspraak>> Find(Expression<Func<Afspraak, bool>> predicate)
    {
        return await WithIncludes()
            .Where(predicate)
            .OrderBy(a => a.DatumTijd)
            .ToListAsync();
    }

    private IQueryable<Afspraak> WithIncludes()
    {
        return Context.Afspraken
            .Include(a => a.Kind)
                .ThenInclude(k => k.Ouder)
            .Include(a => a.Leerkracht)
                .ThenInclude(l => l.Vakken)
            .Include(a => a.Vak);
    }
}
