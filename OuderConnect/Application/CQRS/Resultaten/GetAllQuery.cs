using Application.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.CQRS.Resultaten;

public class GetAllQuery : IRequest<IEnumerable<ResultaatDTO>>
{
}

public class GetAllQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetAllQuery, IEnumerable<ResultaatDTO>>
{
    public async Task<IEnumerable<ResultaatDTO>> Handle(GetAllQuery request, CancellationToken cancellationToken)
    {
        return mapper.Map<IEnumerable<ResultaatDTO>>(await uow.ResultaatRepository.GetAll());
    }
}
