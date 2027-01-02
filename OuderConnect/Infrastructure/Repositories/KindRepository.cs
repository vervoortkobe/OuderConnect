using System.Linq.Expressions;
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

    public override async Task<IEnumerable<Kind>> GetAll()
    {
        return await WithIncludes().ToListAsync();
    }

    public override async Task<Kind?> GetById(int id)
    {
        return await WithIncludes()
            .FirstOrDefaultAsync(k => k.Id == id);
    }

    public override async Task<IEnumerable<Kind>> Find(Expression<Func<Kind, bool>> predicate)
    {
        return await WithIncludes()
            .Where(predicate)
            .ToListAsync();
    }

    private IQueryable<Kind> WithIncludes()
    {
        return Context.Kinderen
            .Include(k => k.Ouder)
            .Include(k => k.Resultaten)
                .ThenInclude(r => r.Vak);
    }
}
