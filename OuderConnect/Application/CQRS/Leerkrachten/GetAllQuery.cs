using Application.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.CQRS.Leerkrachten;

public class GetAllQuery : IRequest<IEnumerable<LeerkrachtDTO>>
{
    public string? Naam { get; init; }

    public string? Vak { get; init; }

    public int? VakId { get; init; }

    public string? Klas { get; init; }
}

public class GetAllQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetAllQuery, IEnumerable<LeerkrachtDTO>>
{
    public async Task<IEnumerable<LeerkrachtDTO>> Handle(GetAllQuery request, CancellationToken cancellationToken)
    {
        var naam = request.Naam?.Trim();
        var vak = request.Vak?.Trim();
        var klas = request.Klas?.Trim();

        var leerkrachten = (await uow.LeerkrachtRepository.GetAll())
            .Where(l =>
                (string.IsNullOrWhiteSpace(naam) || l.Naam.Contains(naam, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(vak) ||
                    l.Vakken.Any(v => v.Naam.Contains(vak, StringComparison.OrdinalIgnoreCase))) &&
                (!request.VakId.HasValue || l.Vakken.Any(v => v.Id == request.VakId.Value)) &&
                (string.IsNullOrWhiteSpace(klas) || l.Klas.Contains(klas, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(l => l.Naam);

        return mapper.Map<IEnumerable<LeerkrachtDTO>>(leerkrachten);
    }
}
