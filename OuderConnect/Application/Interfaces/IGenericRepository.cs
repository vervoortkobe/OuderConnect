using System.Linq.Expressions;

namespace Application.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAll();
    Task<T?> GetById(int id);
    Task<IEnumerable<T>> Find(Expression<Func<T, bool>> predicate);
    Task<T> Create(T newObject);
    Task<T> Update(T modifiedObject);
    Task Delete(int id);
}
