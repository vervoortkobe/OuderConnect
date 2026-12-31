using Microsoft.EntityFrameworkCore;
using OuderConnect.DAL.Contexts;
using OuderConnect.DAL;

namespace OuderConnect.DAL.Repositories
{
    public class OuderRepository : IOuderRepository
    {
        private readonly OuderConnectContext _context;

        public OuderRepository(OuderConnectContext context)
        {
            _context = context;
        }

        public Task<Ouder?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return _context.Ouders
                .Include(o => o.Kinds)
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
        }

        public Task<List<Ouder>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return _context.Ouders
                .Include(o => o.Kinds)
                .ThenInclude(k => k.Afspraken)
                .ToListAsync(cancellationToken);
        }

        public void Create(Ouder ouder)
        {
            _context.Ouders.Add(ouder);
        }

        public void Update(Ouder ouder)
        {
            _context.Ouders.Update(ouder);
        }

        public void Delete(int id)
        {
            var ouderToDelete = _context.Ouders.Find(id)
                ?? throw new KeyNotFoundException($"Ouder with id {id} not found.");
            _context.Ouders.Remove(ouderToDelete);
        }
    }
}