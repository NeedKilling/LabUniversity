using Mvp.Domain.Abstractions;

namespace Mvp.Application.Tests.Fakes;

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    private readonly FakeItemRepository _repository;

    public FakeUnitOfWork(FakeItemRepository repository) => _repository = repository;

    public int SaveChangesCallCount => _repository.SaveChangesCallCount;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        _repository.SaveChanges();

        return Task.FromResult(1);
    }
}
