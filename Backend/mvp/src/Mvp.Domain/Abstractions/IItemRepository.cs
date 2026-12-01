using Mvp.Domain.Entities;

namespace Mvp.Domain.Abstractions;

public interface IItemRepository : IRepository<Item, Guid>
{
    Task<bool> NameExistsAsync(string name, Guid? excludeId = default, CancellationToken cancellationToken = default);
}
