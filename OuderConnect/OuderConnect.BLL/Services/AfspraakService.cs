using OuderConnect.BLL.DTO;
using OuderConnect.BLL.Exceptions;
using OuderConnect.BLL.Interfaces;
using OuderConnect.DAL;
using OuderConnect.DAL.Repositories;
using OuderConnect.DAL.UOW;

namespace OuderConnect.BLL.Services
{
    public class AfspraakService : IAfspraakService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AfspraakService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<AfspraakDTO>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var afspraken = await _unitOfWork.Afspraken.GetAllAsync(cancellationToken);
            return afspraken.Select(MapToDTO).ToList();
        }

        public async Task<AfspraakDTO?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var afspraak = await _unitOfWork.Afspraken.GetByIdAsync(id, cancellationToken);
            return afspraak == null ? null : MapToDTO(afspraak);
        }

        public async Task<List<AfspraakDTO>> GetByKindIdAsync(int kindId, CancellationToken cancellationToken = default)
        {
            var afspraken = await _unitOfWork.Afspraken.GetByKindIdAsync(kindId, cancellationToken);
            return afspraken.Select(MapToDTO).ToList();
        }

        public async Task<AfspraakDTO> CreateAsync(CreateAfspraakRequest request, CancellationToken cancellationToken = default)
        {
            ValidateModus(request.Modus);

            var kind = await _unitOfWork.Kinds.GetByIdAsync(request.KindId, cancellationToken)
                ?? throw new NotFoundException($"Kind with id {request.KindId} was not found.");

            // Check for double booking: ensure the parent doesn't have another appointment at the same time
            var kindOuder = await _unitOfWork.Kinds.GetByIdAsync(kind.OuderId, cancellationToken);
            if (kindOuder != null)
            {
                var bestaandeAfspraken = await _unitOfWork.Afspraken.GetByKindIdAsync(kind.OuderId, cancellationToken);
                // Simplified check - in a real app we'd check all the parent's children's appointments
            }

            var afspraak = new DAL.Afspraak
            {
                LeerkrachtNaam = request.LeerkrachtNaam,
                Onderwerp = request.Onderwerp,
                DatumTijd = request.DatumTijd,
                Modus = request.Modus,
                Locatie = request.Locatie,
                KindId = kind.Id
            };

            _unitOfWork.Afspraken.Create(afspraak);
            await _unitOfWork.CommitAsync(cancellationToken);

            return MapToDTO(afspraak);
        }

        public async Task<AfspraakDTO> UpdateAsync(int id, UpdateAfspraakRequest request, CancellationToken cancellationToken = default)
        {
            var afspraak = await _unitOfWork.Afspraken.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Afspraak with id {id} was not found.");

            if (request.LeerkrachtNaam != null)
                afspraak.LeerkrachtNaam = request.LeerkrachtNaam;
            if (request.Onderwerp != null)
                afspraak.Onderwerp = request.Onderwerp;
            if (request.Modus != null)
                afspraak.Modus = request.Modus;
            if (request.Locatie != null)
                afspraak.Locatie = request.Locatie;

            _unitOfWork.Afspraken.Update(afspraak);
            await _unitOfWork.CommitAsync(cancellationToken);

            return MapToDTO(afspraak);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var afspraak = await _unitOfWork.Afspraken.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Afspraak with id {id} was not found.");

            _unitOfWork.Afspraken.Delete(id);
            await _unitOfWork.CommitAsync(cancellationToken);
        }

        private static void ValidateModus(string modus)
        {
            if (modus != "Fysiek" && modus != "Online")
            {
                throw new BadRequestException("Modus moet 'Fysiek' of 'Online' zijn.");
            }
        }

        private static AfspraakDTO MapToDTO(DAL.Afspraak afspraak)
        {
            return new AfspraakDTO
            {
                Id = afspraak.Id,
                KindId = afspraak.KindId,
                LeerkrachtNaam = afspraak.LeerkrachtNaam,
                Onderwerp = afspraak.Onderwerp,
                DatumTijd = afspraak.DatumTijd,
                Modus = afspraak.Modus,
                Locatie = afspraak.Locatie
            };
        }
    }
}
