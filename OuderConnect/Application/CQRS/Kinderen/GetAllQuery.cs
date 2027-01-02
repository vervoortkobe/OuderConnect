using Application.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.CQRS.Kinderen;

public class GetAllQuery : IRequest<IEnumerable<KindDTO>>
{
}

public class GetAllQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetAllQuery, IEnumerable<KindDTO>>
{
    public async Task<IEnumerable<KindDTO>> Handle(GetAllQuery request, CancellationToken cancellationToken)
    {
        return mapper.Map<IEnumerable<KindDTO>>(await uow.KindRepository.GetAll());
    }
}
