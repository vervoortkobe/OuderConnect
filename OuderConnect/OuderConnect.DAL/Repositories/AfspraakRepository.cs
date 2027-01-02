using Microsoft.EntityFrameworkCore;
using OuderConnect.DAL.Contexts;

namespace OuderConnect.DAL.Repositories
{
    public class AfspraakRepository : IAfspraakRepository
    {
        private readonly OuderConnectContext _context;

        public AfspraakRepository(OuderConnectContext context)
        {
            _context = context;
        }

        public Task<Afspraak?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return _context.Afspraken
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        }

        public Task<List<Afspraak>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return _context.Afspraken
                .ToListAsync(cancellationToken);
        }

        public Task<List<Afspraak>> GetByKindIdAsync(int kindId, CancellationToken cancellationToken = default)
        {
            return _context.Afspraken
                .Where(a => a.KindId == kindId)
                .ToListAsync(cancellationToken);
        }

        public Task<List<Afspraak>> GetByOuderIdAsync(int ouderId, CancellationToken cancellationToken = default)
        {
            return _context.Afspraken
                .Where(a => a.Kind.OuderId == ouderId)
                .ToListAsync(cancellationToken);
        }

        public void Create(Afspraak afspraak)
        {
            _context.Afspraken.Add(afspraak);
        }

        public void Update(Afspraak afspraak)
        {
            _context.Afspraken.Update(afspraak);
        }

        public void Delete(int id)
        {
            var afspraak = _context.Afspraken.Find(id)
                ?? throw new KeyNotFoundException($"Afspraak with id {id} not found.");
            _context.Afspraken.Remove(afspraak);
        }
    }
}
