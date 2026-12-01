namespace Mvp.Domain.Abstractions;

/// <summary>
/// Позволяет общему репозиторию упорядочивать выборку по ключу без reflection.
/// </summary>
public interface IEntity<TId>
{
    TId Id { get; }
}
