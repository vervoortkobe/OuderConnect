using AutoMapper;
using OuderConnect.BLL.DTO;
using OuderConnect.BLL.Exceptions;
using OuderConnect.BLL.Interfaces;
using OuderConnect.DAL.UOW;

namespace OuderConnect.BLL.Services
{
    public class OuderService : IOuderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OuderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<OuderDTO>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var ouders = await _unitOfWork.Ouders.GetAllAsync(cancellationToken);
            return _mapper.Map<List<OuderDTO>>(ouders);
        }

        public async Task<OuderDTO?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var ouder = await _unitOfWork.Ouders.GetByIdAsync(id, cancellationToken);
            return ouder == null ? null : _mapper.Map<OuderDTO>(ouder);
        }

        public async Task<OuderDTO?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new BadRequestException("E-mailadres mag niet leeg zijn.");
            }

            var ouder = await _unitOfWork.Ouders.GetByEmailAsync(email.Trim(), cancellationToken);
            return ouder == null ? null : _mapper.Map<OuderDTO>(ouder);
        }

        public async Task<OuderDTO> CreateAsync(CreateOuderRequest request, CancellationToken cancellationToken = default)
        {
            EnsureVoorkeurIsValid(request.Voorkeur);

            var name = NormalizeName(request.Naam);
            var email = NormalizeEmail(request.Email);

            await EnsureEmailIsUniqueAsync(email, null, cancellationToken);

            var ouder = new DAL.Ouder
            {
                Naam = name,
                Email = email,
                TelefoonNummer = request.TelefoonNummer.Trim(),
                Voorkeur = request.Voorkeur
            };

            _unitOfWork.Ouders.Create(ouder);
            await _unitOfWork.CommitAsync(cancellationToken);

            return _mapper.Map<OuderDTO>(ouder);
        }

        public async Task<OuderDTO> UpdateAsync(int id, CreateOuderRequest request, CancellationToken cancellationToken = default)
        {
            EnsureVoorkeurIsValid(request.Voorkeur);

            var ouder = await _unitOfWork.Ouders.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Ouder with id {id} was not found.");

            var name = NormalizeName(request.Naam);
            var email = NormalizeEmail(request.Email);

            await EnsureEmailIsUniqueAsync(email, id, cancellationToken);

            ouder.Naam = name;
            ouder.Email = email;
            ouder.TelefoonNummer = request.TelefoonNummer.Trim();
            ouder.Voorkeur = request.Voorkeur;

            _unitOfWork.Ouders.Update(ouder);
            await _unitOfWork.CommitAsync(cancellationToken);

            return _mapper.Map<OuderDTO>(ouder);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            _ = await _unitOfWork.Ouders.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Ouder with id {id} was not found.");

            _unitOfWork.Ouders.Delete(id);
            await _unitOfWork.CommitAsync(cancellationToken);
        }

        private static void EnsureVoorkeurIsValid(string voorkeur)
        {
            if (voorkeur != "Fysiek" && voorkeur != "Online")
            {
                throw new BadRequestException("Voorkeur moet 'Fysiek' of 'Online' zijn.");
            }
        }

        private static string NormalizeName(string? name)
        {
            var normalized = string.Join(' ', (name ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

            if (normalized.Length == 0)
            {
                throw new BadRequestException("De naam mag niet leeg zijn.");
            }

            return normalized;
        }

        private static string NormalizeEmail(string? email)
        {
            var normalized = (email ?? string.Empty).Trim();

            if (normalized.Length == 0 || !normalized.Contains('@'))
            {
                throw new BadRequestException("Ongeldig e-mailadres.");
            }

            return normalized;
        }

        private async Task EnsureEmailIsUniqueAsync(string email, int? excludedId, CancellationToken cancellationToken)
        {
            var ouders = await _unitOfWork.Ouders.GetAllAsync(cancellationToken);

            if (ouders.Any(o => o.Id != excludedId && string.Equals(o.Email, email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ConflictException($"Er bestaat al een ouder met e-mailadres '{email}'.");
            }
        }
    }
}
