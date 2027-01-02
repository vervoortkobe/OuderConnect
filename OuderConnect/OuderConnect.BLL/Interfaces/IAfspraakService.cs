using OuderConnect.BLL.DTO;

namespace OuderConnect.BLL.Interfaces
{
    public interface IAfspraakService
    {
        Task<List<AfspraakDTO>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<AfspraakDTO?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<List<AfspraakDTO>> GetByKindIdAsync(int kindId, CancellationToken cancellationToken = default);

        Task<List<AfspraakDTO>> GetByOuderIdAsync(int ouderId, CancellationToken cancellationToken = default);

        Task<AfspraakDTO> CreateAsync(CreateAfspraakRequest request, CancellationToken cancellationToken = default);

        Task<AfspraakDTO> UpdateAsync(int id, UpdateAfspraakRequest request, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
