using Mvp.Application.Common;
using Mvp.Application.Dtos;
using Mvp.Domain.Abstractions;

namespace Mvp.Application.Services;

/// <summary>
/// Универсальный CRUD-сервис. Наследники реализуют маппинг сущности в DTO и правила домена,
/// не переписывая сами методы CRUD — только хуки валидации и маппинга.
/// </summary>
public abstract class CrudService<TEntity, TDto, TCreate, TUpdate, TId>
    where TEntity : class, IEntity<TId>
    where TId : struct
{
    protected CrudService(IRepository<TEntity, TId> repository, IUnitOfWork unitOfWork)
    {
        Repository = repository;
        UnitOfWork = unitOfWork;
    }

    protected IRepository<TEntity, TId> Repository { get; }

    protected IUnitOfWork UnitOfWork { get; }

    public async Task<Result<PagedResult<TDto>>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            return Result<PagedResult<TDto>>.Validation("page должен быть >= 1");
        }

        if (pageSize is < 1 or > 100)
        {
            return Result<PagedResult<TDto>>.Validation("pageSize должен быть в диапазоне 1..100");
        }

        var entities = await Repository.ListAsync((page - 1) * pageSize, pageSize, cancellationToken);
        var totalCount = await Repository.CountAsync(cancellationToken);

        var items = entities.Select(MapToDto).ToList();

        return Result<PagedResult<TDto>>.Success(new PagedResult<TDto>(items, page, pageSize, totalCount));
    }

    public async Task<Result<TDto>> GetByIdAsync(TId id, CancellationToken cancellationToken = default)
    {
        var entity = await Repository.GetByIdAsync(id, cancellationToken);

        return entity is null
            ? Result<TDto>.NotFound($"Сущность с id {id} не найдена")
            : Result<TDto>.Success(MapToDto(entity));
    }

    public async Task<Result<TDto>> CreateAsync(TCreate request, CancellationToken cancellationToken = default)
    {
        var validation = await ValidateCreateAsync(request, cancellationToken);

        if (!validation.IsSuccess)
        {
            return Convert(validation);
        }

        var entity = CreateEntity(request);
        Repository.Add(entity);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TDto>.Success(MapToDto(entity));
    }

    public async Task<Result<TDto>> UpdateAsync(TId id, TUpdate request, CancellationToken cancellationToken = default)
    {
        var validation = await ValidateUpdateAsync(request, cancellationToken);

        if (!validation.IsSuccess)
        {
            return Convert(validation);
        }

        var entity = await Repository.GetByIdAsync(id, cancellationToken);

        if (entity is null)
        {
            return Result<TDto>.NotFound($"Сущность с id {id} не найдена");
        }

        var entityValidation = await ValidateUpdateAsync(entity, request, cancellationToken);

        if (!entityValidation.IsSuccess)
        {
            return Convert(entityValidation);
        }

        ApplyToEntity(entity, request);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TDto>.Success(MapToDto(entity));
    }

    /// <summary>
    /// Хуки валидации возвращают <see cref="Result"/>, потому что проверка может дать
    /// не только 400 (нарушение формата), но и 409 (конфликт уникальности).
    /// </summary>
    protected virtual Task<Result> ValidateCreateAsync(TCreate request, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());

    protected virtual Task<Result> ValidateUpdateAsync(TUpdate request, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());

    protected virtual Task<Result> ValidateUpdateAsync(TEntity entity, TUpdate request, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());

    private static Result<TDto> Convert(Result result) => result.Status switch
    {
        ResultStatus.Conflict => Result<TDto>.Conflict(result.Error!.Message),
        ResultStatus.NotFound => Result<TDto>.NotFound(result.Error!.Message),
        _ => Result<TDto>.Validation(result.Error!.Message)
    };

    protected abstract TDto MapToDto(TEntity entity);

    protected abstract TEntity CreateEntity(TCreate request);

    protected abstract void ApplyToEntity(TEntity entity, TUpdate request);
}
