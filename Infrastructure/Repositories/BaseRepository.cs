using System.Linq.Expressions;
using Domain.Abstraction;
using Domain.Interfaces.Repositories;
using Domain.Interfaces.Specification;
using Infrastructure.Contexts;
using Infrastructure.Specification;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;
// The BaseRepository class is a generic repository implementation that provides basic CRUD operations for entities of type TEntity with an int primary key.
// It implements the IBaseRepository interface, which defines the contract for repository operations.
// The BaseRepository class uses Entity Framework Core's DbContext to interact with the database and perform operations on the underlying data store.
// The class provides methods for adding, retrieving, updating, and deleting entities, as well as methods for counting entities and executing queries with specifications.

public class BaseRepository<TEntity>
: IBaseRepository<TEntity>
where TEntity : IEntity
{
    public BaseRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<TEntity>();
    }

    protected readonly AppDbContext _context;
    private readonly DbSet<TEntity> _dbSet;

    public async Task<bool> Add(TEntity model)
    {
        await _dbSet.AddAsync(model);
        return true;
    }

    public async Task<IReadOnlyList<TEntity>> GetAll()
    {
        var value = await _dbSet.AsNoTracking().ToListAsync();
        return value;
    }

    public async Task<TEntity?> GetById(int id)
    {
        var value = await _dbSet.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return value;
    }

    public async Task<bool> Remove(int id)
    {
        var model = await GetById(id);
        if (model != null)
        {
            _dbSet.Remove(model);
            return true;
        }
        return false;
    }

    public async Task<bool> Update(TEntity model)
    {
        _dbSet.Update(model);
        return true;
    }
    public async Task<int> Count()
    {
        var value = await _dbSet.AsNoTracking().CountAsync();
        return value;
    }

    public async Task<bool> Any(Expression<Func<TEntity, bool>> filter)
    {
        return await _dbSet.AnyAsync(filter);
    }

    public async Task<decimal> Sum(Expression<Func<TEntity, bool>> filter, Expression<Func<TEntity, decimal>> selector)
    {
        return await _dbSet.Where(filter).SumAsync(selector);
    }

    //=======================================================

    public async Task<IReadOnlyList<TEntity>> GetAllWithSpec(
        ISpecification<TEntity> spec)
    {
        var baseQuery = _dbSet.AsNoTracking();
        return await SpecificationEvaluator.GenerateQuery<TEntity>(
            baseQuery,
            spec
        ).ToListAsync();
    }

    // The id filter runs in SQL, so only one row is read
    public async Task<TEntity?> GetByIdWithSpec(
        ISpecification<TEntity> spec,
        int id)
    {
        return await SpecificationEvaluator.GenerateQuery<TEntity>(
            _dbSet.AsNoTracking(),
            spec
        ).FirstOrDefaultAsync(x => x.Id == id);
    }

    // COUNT(*) in SQL with the same filter. Includes, order and pagination don't change a count.
    public async Task<int> CountWithSpec(ISpecification<TEntity> spec)
    {
        var query = _dbSet.AsNoTracking();
        if (spec.Criteria != null)
        {
            query = query.Where(spec.Criteria);
        }
        return await query.CountAsync();
    }

    //=======================================================
    public async Task<bool> SaveChangesAsync()
    {
        var result = await _context.SaveChangesAsync() > 0;
        return result;
    }
}
