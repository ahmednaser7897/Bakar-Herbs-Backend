using System.Linq.Expressions;
using Domain.Abstraction;
using Domain.Specification;

namespace Domain.Interfaces.Specification;

public interface ISpecification<TEntity> where TEntity : IEntity
{
    //1- where condition
    Expression<Func<TEntity, bool>>? Criteria { get; }

    //2- Join ralated entities
    List<Expression<Func<TEntity, object>>> Includes { get; }

    // Nested relations by path, e.g. "Items.Product". EF can't express these in the typed list.
    List<string> IncludePaths { get; }

    //3-order by with flag descending
    List<OrderExpression<TEntity>> OrderBy { get; }

    //4- Pagination
    int? Take { get; }//how many records to take
    int? Skip { get; }//how many records to skip
    bool IsPaginationEnabled { get; }
}
