namespace OuderConnect.DAL.Repositories
{
    public interface IKindRepository
    {
        Task<Kind?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<List<Kind>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<List<Kind>> GetByOuderIdAsync(int ouderId, CancellationToken cancellationToken = default);

        void Create(Kind kind);

        void Update(Kind kind);

        void Delete(int id);
    }
}
