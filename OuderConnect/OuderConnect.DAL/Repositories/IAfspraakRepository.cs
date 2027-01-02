namespace OuderConnect.DAL.Repositories
{
    public interface IAfspraakRepository
    {
        Task<Afspraak?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<List<Afspraak>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<List<Afspraak>> GetByKindIdAsync(int kindId, CancellationToken cancellationToken = default);

        Task<List<Afspraak>> GetByOuderIdAsync(int ouderId, CancellationToken cancellationToken = default);

        void Create(Afspraak afspraak);

        void Update(Afspraak afspraak);

        void Delete(int id);
    }
}
