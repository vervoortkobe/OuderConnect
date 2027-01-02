using AutoMapper;
using OuderConnect.BLL.DTO;
using OuderConnect.BLL.Exceptions;
using OuderConnect.BLL.Interfaces;
using OuderConnect.DAL.UOW;

namespace OuderConnect.BLL.Services
{
    public class KindService : IKindService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public KindService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<KindDTO>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var kinds = await _unitOfWork.Kinds.GetAllAsync(cancellationToken);
            return _mapper.Map<List<KindDTO>>(kinds);
        }

        public async Task<KindDTO?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var kind = await _unitOfWork.Kinds.GetByIdAsync(id, cancellationToken);
            return kind == null ? null : _mapper.Map<KindDTO>(kind);
        }

        public async Task<List<KindDTO>> GetByOuderIdAsync(int ouderId, CancellationToken cancellationToken = default)
        {
            var kinds = await _unitOfWork.Kinds.GetByOuderIdAsync(ouderId, cancellationToken);
            return _mapper.Map<List<KindDTO>>(kinds);
        }

        public async Task<KindDTO> CreateAsync(CreateKindRequest request, CancellationToken cancellationToken = default)
        {
            _ = await _unitOfWork.Ouders.GetByIdAsync(request.OuderId, cancellationToken)
                ?? throw new NotFoundException($"Ouder with id {request.OuderId} was not found.");

            var kind = new DAL.Kind
            {
                Naam = request.Naam.Trim(),
                Klas = request.Klas.Trim(),
                OuderId = request.OuderId
            };

            _unitOfWork.Kinds.Create(kind);
            await _unitOfWork.CommitAsync(cancellationToken);

            return _mapper.Map<KindDTO>(kind);
        }

        public async Task<KindDTO> UpdateAsync(int id, CreateKindRequest request, CancellationToken cancellationToken = default)
        {
            var kind = await _unitOfWork.Kinds.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Kind with id {id} was not found.");

            _ = await _unitOfWork.Ouders.GetByIdAsync(request.OuderId, cancellationToken)
                ?? throw new NotFoundException($"Ouder with id {request.OuderId} was not found.");

            kind.Naam = request.Naam.Trim();
            kind.Klas = request.Klas.Trim();
            kind.OuderId = request.OuderId;

            _unitOfWork.Kinds.Update(kind);
            await _unitOfWork.CommitAsync(cancellationToken);

            return _mapper.Map<KindDTO>(kind);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            _ = await _unitOfWork.Kinds.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Kind with id {id} was not found.");

            _unitOfWork.Kinds.Delete(id);
            await _unitOfWork.CommitAsync(cancellationToken);
        }
    }
}
