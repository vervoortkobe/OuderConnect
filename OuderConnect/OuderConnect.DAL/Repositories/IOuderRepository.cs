namespace OuderConnect.DAL.Repositories
{
    public interface IOuderRepository
    {
        Task<Ouder?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<Ouder?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

        Task<List<Ouder>> GetAllAsync(CancellationToken cancellationToken = default);

        void Create(Ouder ouder);

        void Update(Ouder ouder);

        void Delete(int id);
    }
}
