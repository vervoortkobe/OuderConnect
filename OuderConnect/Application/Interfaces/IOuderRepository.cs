using Domain.Model.Ouders;

namespace Application.Interfaces;

public interface IOuderRepository : IGenericRepository<Ouder>
{
    Task<Ouder?> GetByEmail(string email);
}
