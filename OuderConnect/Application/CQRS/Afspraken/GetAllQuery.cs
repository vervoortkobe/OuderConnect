using Application.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.CQRS.Afspraken;

public class GetAllQuery : IRequest<IEnumerable<AfspraakDTO>>
{
}

public class GetAllQueryHandler(IUnitOfWork uow, IMapper mapper) : IRequestHandler<GetAllQuery, IEnumerable<AfspraakDTO>>
{
    public async Task<IEnumerable<AfspraakDTO>> Handle(GetAllQuery request, CancellationToken cancellationToken)
    {
        return mapper.Map<IEnumerable<AfspraakDTO>>(await uow.AfspraakRepository.GetAll());
    }
}
