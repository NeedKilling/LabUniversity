using Mvp.Domain.Abstractions;
using Mvp.Domain.Entities;

namespace Mvp.Application.Tests.Fakes;

/// <summary>
/// Репозиторий в памяти: Application-тесты не должны зависеть от БД.
/// </summary>
internal sealed class FakeItemRepository : IItemRepository
{
    private readonly List<Item> _items = [];

    public int SaveChangesCallCount { get; private set; }

    public Task<Item?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.FirstOrDefault(item => item.Id == id));

    public Task<IReadOnlyList<Item>> ListAsync(int skip, int take, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Item>>(_items.OrderBy(item => item.Id).Skip(skip).Take(take).ToList());

    public Task<int> CountAsync(CancellationToken cancellationToken = default) => Task.FromResult(_items.Count);

    public Task<bool> NameExistsAsync(string name, Guid? excludeId = default, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.Any(item => item.Name == name && (excludeId is null || item.Id != excludeId)));

    public void Add(Item entity) => _items.Add(entity);

    public void Remove(Item entity) => _items.Remove(entity);

    public void Clear() => _items.Clear();

    public void SaveChanges() => SaveChangesCallCount++;
}
