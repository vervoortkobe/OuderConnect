using Application.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.CQRS.Ouders;

public class GetAllQuery : IRequest<IEnumerable<OuderDTO>>
{
}

public class GetAllQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetAllQuery, IEnumerable<OuderDTO>>
{
    public async Task<IEnumerable<OuderDTO>> Handle(GetAllQuery request, CancellationToken cancellationToken)
    {
        return mapper.Map<IEnumerable<OuderDTO>>(await uow.OuderRepository.GetAll());
    }
}
