namespace Mvp.Domain.Abstractions;

/// <summary>
/// Общий контракт доступа к данным. Доменный слой не знает ни про EF Core, ни про SQL.
/// Наследники добавляют доменно-специфичные запросы.
/// </summary>
public interface IRepository<TEntity, TId>
    where TEntity : class, IEntity<TId>
    where TId : struct
{
    Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> ListAsync(int skip, int take, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    void Add(TEntity entity);

    void Remove(TEntity entity);
}
