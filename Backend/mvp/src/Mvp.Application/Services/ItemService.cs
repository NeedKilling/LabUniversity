using Mvp.Application.Common;
using Mvp.Application.Dtos;
using Mvp.Domain.Abstractions;
using Mvp.Domain.Entities;

namespace Mvp.Application.Services;

public interface IItemService
{
    Task<Result<PagedResult<ItemDto>>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    Task<Result<ItemDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<ItemDto>> CreateAsync(CreateItemRequest request, CancellationToken cancellationToken = default);

    Task<Result<ItemDto>> UpdateAsync(Guid id, UpdateItemRequest request, CancellationToken cancellationToken = default);
}

/// <summary>
/// Конкретный сервис для Item: к базовому CRUD добавляет правила предметной области —
/// уникальность имени и ограничения длины. Сами методы CRUD не переопределяются.
/// </summary>
public sealed class ItemService(IItemRepository repository, IUnitOfWork unitOfWork)
    : CrudService<Item, ItemDto, CreateItemRequest, UpdateItemRequest, Guid>(repository, unitOfWork),
        IItemService
{
    private const int NameMaxLength = 200;
    private const int DescriptionMaxLength = 2000;

    protected override async Task<Result> ValidateCreateAsync(CreateItemRequest request, CancellationToken cancellationToken)
    {
        if (Validate(request.Name, request.Description) is { } validationError)
        {
            return Result.Validation(validationError);
        }

        return await repository.NameExistsAsync(request.Name, excludeId: null, cancellationToken)
            ? Result.Conflict($"Элемент с именем '{request.Name}' уже существует")
            : Result.Success();
    }

    protected override Task<Result> ValidateUpdateAsync(UpdateItemRequest request, CancellationToken cancellationToken) =>
        Task.FromResult(Validate(request.Name, request.Description) is { } validationError
            ? Result.Validation(validationError)
            : Result.Success());

    protected override async Task<Result> ValidateUpdateAsync(Item entity, UpdateItemRequest request, CancellationToken cancellationToken) =>
        await repository.NameExistsAsync(request.Name, excludeId: entity.Id, cancellationToken)
            ? Result.Conflict($"Элемент с именем '{request.Name}' уже существует")
            : Result.Success();

    protected override Item CreateEntity(CreateItemRequest request) => Item.Create(request.Name, request.Description);

    protected override void ApplyToEntity(Item entity, UpdateItemRequest request) =>
        entity.Update(request.Name, request.Description);

    protected override ItemDto MapToDto(Item entity) =>
        new(entity.Id, entity.Name, entity.Description, entity.CreatedAt, entity.UpdatedAt);

    private static string? Validate(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "name обязателен";
        }

        if (name.Length > NameMaxLength)
        {
            return $"name не должен превышать {NameMaxLength} символов";
        }

        if (description is { Length: > DescriptionMaxLength })
        {
            return $"description не должен превышать {DescriptionMaxLength} символов";
        }

        return null;
    }
}
