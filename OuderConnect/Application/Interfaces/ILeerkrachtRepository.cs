using Domain.Model.Leerkrachten;

namespace Application.Interfaces;

public interface ILeerkrachtRepository : IGenericRepository<Leerkracht>
{
    Task<Leerkracht?> GetByEmail(string email);

    Task<Leerkracht?> GetByName(string naam);
}
