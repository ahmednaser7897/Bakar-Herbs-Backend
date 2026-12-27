using System.Linq.Expressions;
using Domain.Abstraction;
using Domain.Interfaces.Specification;

namespace Domain.Interfaces.Repositories;

public interface IBaseRepository<TEntity> where TEntity : IEntity
{
    //Basic Repository operations Async with not use specification pattern
    Task<TEntity?> GetById(int id);
    //IReadOnlyList is used to return a read-only collection of entities, 
    // which means that the caller cannot modify the collection directly. 
    //This is useful for encapsulation and ensuring that the internal state of the repository 
    // is not altered by external code.
    Task<IReadOnlyList<TEntity>> GetAll();
    Task<bool> Add(TEntity model);
    Task<bool> Update(TEntity model);
    Task<bool> Remove(int id);
    Task<int> Count();
    // Answered by SQL without loading the rows
    Task<bool> Any(Expression<Func<TEntity, bool>> filter);
    Task<decimal> Sum(Expression<Func<TEntity, bool>> filter, Expression<Func<TEntity, decimal>> selector);
    //---------------------------------------------
    //Basic Repository operations Async with use specification pattern
    Task<TEntity?> GetByIdWithSpec(ISpecification<TEntity> spec, int id);
    Task<IReadOnlyList<TEntity>> GetAllWithSpec(ISpecification<TEntity> spec);
    Task<int> CountWithSpec(ISpecification<TEntity> Spec);
    //---------------------------------------------
    Task<bool> SaveChangesAsync();
    //---------------------------------------------
}
