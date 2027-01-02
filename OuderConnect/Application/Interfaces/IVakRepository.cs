using Domain.Model.Vakken;

namespace Application.Interfaces;

public interface IVakRepository : IGenericRepository<Vak>
{
    Task<Vak?> GetByName(string naam);
}
