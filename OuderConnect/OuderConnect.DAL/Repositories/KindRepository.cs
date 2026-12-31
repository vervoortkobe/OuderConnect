using Microsoft.EntityFrameworkCore;
using OuderConnect.DAL.Contexts;
using OuderConnect.DAL;

namespace OuderConnect.DAL.Repositories
{
    public class KindRepository : IKindRepository
    {
        private readonly OuderConnectContext _context;

        public KindRepository(OuderConnectContext context)
        {
            _context = context;
        }

        public Task<Kind?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return _context.Kinds
                .Include(k => k.Ouder)
                .FirstOrDefaultAsync(k => k.Id == id, cancellationToken);
        }

        public Task<List<Kind>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return _context.Kinds
                .Include(k => k.Ouder)
                .ThenInclude(o => o.Kinds)
                .ToListAsync(cancellationToken);
        }

        public void Create(Kind kind)
        {
            _context.Kinds.Add(kind);
        }

        public void Update(Kind kind)
        {
            _context.Kinds.Update(kind);
        }

        public void Delete(int id)
        {
            var kind = _context.Kinds.Find(id)
                ?? throw new KeyNotFoundException($"Kind with id {id} not found.");
            _context.Kinds.Remove(kind);
        }
    }
}