using Microsoft.EntityFrameworkCore;
using Mvp.Domain.Abstractions;
using Mvp.Domain.Entities;
using Mvp.Infrastructure.Persistence;

namespace Mvp.Infrastructure.Repositories;

public sealed class ItemRepository(AppDbContext context)
    : RepositoryBase<Item, Guid>(context), IItemRepository
{
    public Task<bool> NameExistsAsync(string name, Guid? excludeId = default, CancellationToken cancellationToken = default) =>
        Context.Items
            .AsNoTracking()
            .AnyAsync(item => item.Name == name && (excludeId == null || item.Id != excludeId), cancellationToken);
}
