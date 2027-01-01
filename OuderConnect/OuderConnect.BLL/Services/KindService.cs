using AutoMapper;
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

            return _mapper.Map<KindDTO>(kind);
        }

        public async Task<KindDTO> UpdateAsync(int id, CreateKindRequest request, CancellationToken cancellationToken = default)
        {
            var kind = await _unitOfWork.Kinds.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Kind with id {id} was not found.");

            kind.Naam = request.Naam;
            kind.Klas = request.Klas;

            _unitOfWork.Kinds.Update(kind);
            await _unitOfWork.CommitAsync(cancellationToken);

            return _mapper.Map<KindDTO>(kind);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var kind = await _unitOfWork.Kinds.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Kind with id {id} was not found.");

            _unitOfWork.Kinds.Delete(id);
            await _unitOfWork.CommitAsync(cancellationToken);
        }
    }
}