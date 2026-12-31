using OuderConnect.BLL.DTO;
using OuderConnect.BLL.Exceptions;
using OuderConnect.BLL.Interfaces;
using OuderConnect.DAL;
using OuderConnect.DAL.Repositories;
using OuderConnect.DAL.UOW;

namespace OuderConnect.BLL.Services
{
    public class KindService : IKindService
    {
        private readonly IUnitOfWork _unitOfWork;

        public KindService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<KindDTO>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var kinds = await _unitOfWork.Kinds.GetAllAsync(cancellationToken);
            return kinds.Select(MapToDTO).ToList();
        }

        public async Task<KindDTO?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var kind = await _unitOfWork.Kinds.GetByIdAsync(id, cancellationToken);
            return kind == null ? null : MapToDTO(kind);
        }

        public async Task<KindDTO> CreateAsync(CreateKindRequest request, CancellationToken cancellationToken = default)
        {
            var ouder = await _unitOfWork.Ouders.GetByIdAsync(1, cancellationToken)
                ?? throw new NotFoundException("Standaard ouder met id 1 niet gevonden.");

            var kind = new DAL.Kind
            {
                Naam = request.Naam,
                Klas = request.Klas,
                OuderId = ouder.Id
            };

            _unitOfWork.Kinds.Create(kind);
            await _unitOfWork.CommitAsync(cancellationToken);

            return MapToDTO(kind);
        }

        public async Task<KindDTO> UpdateAsync(int id, CreateKindRequest request, CancellationToken cancellationToken = default)
        {
            var kind = await _unitOfWork.Kinds.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Kind with id {id} was not found.");

            kind.Naam = request.Naam;
            kind.Klas = request.Klas;

            _unitOfWork.Kinds.Update(kind);
            await _unitOfWork.CommitAsync(cancellationToken);

            return MapToDTO(kind);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var kind = await _unitOfWork.Kinds.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Kind with id {id} was not found.");

            _unitOfWork.Kinds.Delete(id);
            await _unitOfWork.CommitAsync(cancellationToken);
        }

        private static KindDTO MapToDTO(DAL.Kind kind)
        {
            return new KindDTO
            {
                Id = kind.Id,
                Naam = kind.Naam,
                Klas = kind.Klas,
                OuderId = kind.OuderId
            };
        }
    }
}