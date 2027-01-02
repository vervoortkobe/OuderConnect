using System.Linq.Expressions;
using Application.Interfaces;
using Domain.Model.Resultaten;
using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ResultaatRepository : GenericRepository<Resultaat>, IResultaatRepository
{
    public ResultaatRepository(OuderConnectContext context)
        : base(context)
    {
    }

    public override async Task<IEnumerable<Resultaat>> GetAll()
    {
        return await WithIncludes()
            .OrderBy(r => r.KindId)
            .ThenBy(r => r.Vak != null ? r.Vak.Naam : string.Empty)
            .ToListAsync();
    }

    public override async Task<Resultaat?> GetById(int id)
    {
        return await WithIncludes()
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public override async Task<IEnumerable<Resultaat>> Find(Expression<Func<Resultaat, bool>> predicate)
    {
        return await WithIncludes()
            .Where(predicate)
            .OrderBy(r => r.Vak != null ? r.Vak.Naam : string.Empty)
            .ToListAsync();
    }

    private IQueryable<Resultaat> WithIncludes()
    {
        return Context.Resultaten
            .Include(r => r.Kind)
            .Include(r => r.Vak);
    }
}
