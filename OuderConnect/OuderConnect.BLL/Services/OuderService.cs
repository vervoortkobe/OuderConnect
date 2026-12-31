using OuderConnect.BLL.DTO;
using OuderConnect.BLL.Exceptions;
using OuderConnect.BLL.Interfaces;
using OuderConnect.DAL;
using OuderConnect.DAL.Repositories;
using OuderConnect.DAL.UOW;

namespace OuderConnect.BLL.Services
{
    public class OuderService : IOuderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OuderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<OuderDTO>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var ouders = await _unitOfWork.Ouders.GetAllAsync(cancellationToken);
            return ouders.Select(MapToDTO).ToList();
        }

        public async Task<OuderDTO?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var ouder = await _unitOfWork.Ouders.GetByIdAsync(id, cancellationToken);
            return ouder == null ? null : MapToDTO(ouder);
        }

        public async Task<OuderDTO> CreateAsync(CreateOuderRequest request, CancellationToken cancellationToken = default)
        {
            EnsureVoorkeurIsValid(request.Voorkeur);

            var name = NormalizeName(request.Naam);

            await EnsureEmailIsUniqueAsync(name, null, cancellationToken);

            var ouder = new DAL.Ouder
            {
                Naam = name,
                Email = request.Email,
                TelefoonNummer = request.TelefoonNummer,
                Voorkeur = request.Voorkeur
            };

            _unitOfWork.Ouders.Create(ouder);
            await _unitOfWork.CommitAsync(cancellationToken);

            return MapToDTO(ouder);
        }

        public async Task<OuderDTO> UpdateAsync(int id, CreateOuderRequest request, CancellationToken cancellationToken = default)
        {
            EnsureVoorkeurIsValid(request.Voorkeur);

            var ouder = await _unitOfWork.Ouders.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Ouder with id {id} was not found.");

            var name = NormalizeName(request.Naam);

            await EnsureEmailIsUniqueAsync(name, id, cancellationToken);

            ouder.Naam = name;
            ouder.Email = request.Email;
            ouder.TelefoonNummer = request.TelefoonNummer;
            ouder.Voorkeur = request.Voorkeur;

            _unitOfWork.Ouders.Update(ouder);
            await _unitOfWork.CommitAsync(cancellationToken);

            return MapToDTO(ouder);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var ouder = await _unitOfWork.Ouders.GetByIdAsync(id, cancellationToken)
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
            var normalized = string.Join(' ', (name ?? string.Empty).Split((char[])null, StringSplitOptions.RemoveEmptyEntries));

            if (normalized.Length == 0)
            {
                throw new BadRequestException("De naam mag niet leeg zijn.");
            }

            return normalized;
        }

        private async Task EnsureEmailIsUniqueAsync(string name, int? excludedId, CancellationToken cancellationToken)
        {
            var ouders = await _unitOfWork.Ouders.GetAllAsync(cancellationToken);

            if (ouders.Any(o => o.Id != excludedId && string.Equals(o.Email, name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ConflictException($"Er bestaat al een ouder met e-mailadres '{name}'.");
            }
        }

        private static OuderDTO MapToDTO(DAL.Ouder ouder)
        {
            return new OuderDTO
            {
                Id = ouder.Id,
                Naam = ouder.Naam,
                Email = ouder.Email,
                TelefoonNummer = ouder.TelefoonNummer,
                Voorkeur = ouder.Voorkeur
            };
        }
    }
}
