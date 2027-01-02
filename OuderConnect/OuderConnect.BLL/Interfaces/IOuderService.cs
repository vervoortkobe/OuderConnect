using OuderConnect.BLL.DTO;

namespace OuderConnect.BLL.Interfaces
{
    public interface IOuderService
    {
        Task<List<OuderDTO>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<OuderDTO?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<OuderDTO?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

        Task<OuderDTO> CreateAsync(CreateOuderRequest request, CancellationToken cancellationToken = default);

        Task<OuderDTO> UpdateAsync(int id, CreateOuderRequest request, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
