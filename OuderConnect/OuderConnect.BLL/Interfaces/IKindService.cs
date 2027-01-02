using OuderConnect.BLL.DTO;

namespace OuderConnect.BLL.Interfaces
{
    public interface IKindService
    {
        Task<List<KindDTO>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<KindDTO?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<List<KindDTO>> GetByOuderIdAsync(int ouderId, CancellationToken cancellationToken = default);

        Task<KindDTO> CreateAsync(CreateKindRequest request, CancellationToken cancellationToken = default);

        Task<KindDTO> UpdateAsync(int id, CreateKindRequest request, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
