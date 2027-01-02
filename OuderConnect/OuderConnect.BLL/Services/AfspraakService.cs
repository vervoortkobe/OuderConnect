using AutoMapper;
using OuderConnect.BLL.DTO;
using OuderConnect.BLL.Exceptions;
using OuderConnect.BLL.Interfaces;
using OuderConnect.DAL.UOW;

namespace OuderConnect.BLL.Services
{
    public class AfspraakService : IAfspraakService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AfspraakService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<AfspraakDTO>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var afspraken = await _unitOfWork.Afspraken.GetAllAsync(cancellationToken);
            return _mapper.Map<List<AfspraakDTO>>(afspraken);
        }

        public async Task<AfspraakDTO?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var afspraak = await _unitOfWork.Afspraken.GetByIdAsync(id, cancellationToken);
            return afspraak == null ? null : _mapper.Map<AfspraakDTO>(afspraak);
        }

        public async Task<List<AfspraakDTO>> GetByKindIdAsync(int kindId, CancellationToken cancellationToken = default)
        {
            var afspraken = await _unitOfWork.Afspraken.GetByKindIdAsync(kindId, cancellationToken);
            return _mapper.Map<List<AfspraakDTO>>(afspraken);
        }

        public async Task<List<AfspraakDTO>> GetByOuderIdAsync(int ouderId, CancellationToken cancellationToken = default)
        {
            var afspraken = await _unitOfWork.Afspraken.GetByOuderIdAsync(ouderId, cancellationToken);
            return _mapper.Map<List<AfspraakDTO>>(afspraken);
        }

        public async Task<AfspraakDTO> CreateAsync(CreateAfspraakRequest request, CancellationToken cancellationToken = default)
        {
            ValidateModus(request.Modus);

            var kind = await _unitOfWork.Kinds.GetByIdAsync(request.KindId, cancellationToken)
                ?? throw new NotFoundException($"Kind with id {request.KindId} was not found.");

            var datumTijd = NormalizeDatumTijd(request.DatumTijd);

            // Een ouder mag op hetzelfde moment niet twee afspraken hebben (ook niet voor verschillende kinderen).
            await EnsureNoDoubleBookingAsync(kind.OuderId, datumTijd, null, cancellationToken);

            var afspraak = new DAL.Afspraak
            {
                LeerkrachtNaam = request.LeerkrachtNaam.Trim(),
                Onderwerp = request.Onderwerp.Trim(),
                DatumTijd = datumTijd,
                Modus = request.Modus,
                Locatie = request.Locatie.Trim(),
                KindId = kind.Id
            };

            _unitOfWork.Afspraken.Create(afspraak);
            await _unitOfWork.CommitAsync(cancellationToken);

            return _mapper.Map<AfspraakDTO>(afspraak);
        }

        public async Task<AfspraakDTO> UpdateAsync(int id, UpdateAfspraakRequest request, CancellationToken cancellationToken = default)
        {
            var afspraak = await _unitOfWork.Afspraken.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Afspraak with id {id} was not found.");

            if (request.Modus != null)
            {
                ValidateModus(request.Modus);
                afspraak.Modus = request.Modus;
            }

            if (request.LeerkrachtNaam != null)
                afspraak.LeerkrachtNaam = request.LeerkrachtNaam.Trim();
            if (request.Onderwerp != null)
                afspraak.Onderwerp = request.Onderwerp.Trim();
            if (request.Locatie != null)
                afspraak.Locatie = request.Locatie.Trim();
            if (request.DatumTijd.HasValue)
                afspraak.DatumTijd = NormalizeDatumTijd(request.DatumTijd.Value);

            var kindId = afspraak.KindId;
            if (request.KindId.HasValue && request.KindId.Value != afspraak.KindId)
            {
                _ = await _unitOfWork.Kinds.GetByIdAsync(request.KindId.Value, cancellationToken)
                    ?? throw new NotFoundException($"Kind with id {request.KindId.Value} was not found.");
                afspraak.KindId = request.KindId.Value;
                kindId = request.KindId.Value;
            }

            var kind = await _unitOfWork.Kinds.GetByIdAsync(kindId, cancellationToken)
                ?? throw new NotFoundException($"Kind with id {kindId} was not found.");

            await EnsureNoDoubleBookingAsync(kind.OuderId, afspraak.DatumTijd, afspraak.Id, cancellationToken);

            _unitOfWork.Afspraken.Update(afspraak);
            await _unitOfWork.CommitAsync(cancellationToken);

            return _mapper.Map<AfspraakDTO>(afspraak);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            _ = await _unitOfWork.Afspraken.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Afspraak with id {id} was not found.");

            _unitOfWork.Afspraken.Delete(id);
            await _unitOfWork.CommitAsync(cancellationToken);
        }

        private async Task EnsureNoDoubleBookingAsync(
            int ouderId,
            DateTime datumTijd,
            int? excludedAfspraakId,
            CancellationToken cancellationToken)
        {
            var afspraken = await _unitOfWork.Afspraken.GetByOuderIdAsync(ouderId, cancellationToken);

            var conflict = afspraken.FirstOrDefault(a =>
                a.Id != excludedAfspraakId &&
                Math.Abs((a.DatumTijd - datumTijd).TotalMinutes) < 1);

            if (conflict != null)
            {
                throw new ConflictException(
                    $"Deze ouder heeft al een afspraak op {conflict.DatumTijd:dd/MM/yyyy HH:mm} bij {conflict.LeerkrachtNaam}. Kies een ander tijdslot.");
            }
        }

        private static DateTime NormalizeDatumTijd(DateTime datumTijd)
        {
            return new DateTime(datumTijd.Year, datumTijd.Month, datumTijd.Day, datumTijd.Hour, datumTijd.Minute, 0, datumTijd.Kind);
        }

        private static void ValidateModus(string modus)
        {
            if (modus != "Fysiek" && modus != "Online")
            {
                throw new BadRequestException("Modus moet 'Fysiek' of 'Online' zijn.");
            }
        }
    }
}
