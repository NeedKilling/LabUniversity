using Microsoft.EntityFrameworkCore;
using Mvp.Domain.Abstractions;
using Mvp.Infrastructure.Persistence;

namespace Mvp.Infrastructure.Repositories;

public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
