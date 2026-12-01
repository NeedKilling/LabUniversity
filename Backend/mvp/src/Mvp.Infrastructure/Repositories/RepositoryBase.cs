using Microsoft.EntityFrameworkCore;
using Mvp.Domain.Abstractions;
using Mvp.Infrastructure.Persistence;

namespace Mvp.Infrastructure.Repositories;

/// <summary>
/// Универсальная EF-реализация репозитория: чтение по ключу, пагинированный список с
/// упорядочиванием по ключу, счётчик, добавление и удаление.
/// </summary>
public class RepositoryBase<TEntity, TId>(AppDbContext context) : IRepository<TEntity, TId>
    where TEntity : class, IEntity<TId>
    where TId : struct
{
    protected AppDbContext Context { get; } = context;

    public Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken = default) =>
        Context.Set<TEntity>().FindAsync([id], cancellationToken).AsTask();

    public async Task<IReadOnlyList<TEntity>> ListAsync(int skip, int take, CancellationToken cancellationToken = default) =>
        await Context.Set<TEntity>()
            .AsNoTracking()
            .OrderBy(entity => entity.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        Context.Set<TEntity>().CountAsync(cancellationToken);

    public void Add(TEntity entity) => Context.Set<TEntity>().Add(entity);

    public void Remove(TEntity entity) => Context.Set<TEntity>().Remove(entity);
}
