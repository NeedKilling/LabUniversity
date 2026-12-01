namespace Mvp.Domain.Abstractions;

/// <summary>
/// Граница транзакции. Application знает про интерфейс, Infrastructure знает про EF Core.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
