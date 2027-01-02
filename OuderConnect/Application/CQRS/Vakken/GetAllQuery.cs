using Application.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.CQRS.Vakken;

public class GetAllQuery : IRequest<IEnumerable<VakDTO>>
{
}

public class GetAllQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetAllQuery, IEnumerable<VakDTO>>
{
    public async Task<IEnumerable<VakDTO>> Handle(GetAllQuery request, CancellationToken cancellationToken)
    {
        var vakken = (await uow.VakRepository.GetAll()).OrderBy(v => v.Naam);
        return mapper.Map<IEnumerable<VakDTO>>(vakken);
    }
}
