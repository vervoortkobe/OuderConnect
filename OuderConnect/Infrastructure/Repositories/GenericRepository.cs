using System.Linq.Expressions;
using Application.Exceptions;
using Application.Interfaces;
using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public abstract class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly OuderConnectContext Context;
    protected readonly DbSet<T> DbSet;

    protected GenericRepository(OuderConnectContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public virtual async Task<IEnumerable<T>> GetAll()
    {
        return await DbSet.ToListAsync();
    }

    public virtual async Task<T?> GetById(int id)
    {
        return await DbSet.FindAsync(id);
    }

    public virtual async Task<IEnumerable<T>> Find(Expression<Func<T, bool>> predicate)
    {
        return await DbSet.Where(predicate).ToListAsync();
    }

    public async Task<T> Create(T newObject)
    {
        await DbSet.AddAsync(newObject);
        return newObject;
    }

    public async Task<T> Update(T modifiedObject)
    {
        DbSet.Update(modifiedObject);
        return modifiedObject;
    }

    public async Task Delete(int id)
    {
        var entity = await DbSet.FindAsync(id)
            ?? throw new RelationNotFoundException($"{typeof(T).Name} with id {id} was not found.");
        DbSet.Remove(entity);
    }
}
