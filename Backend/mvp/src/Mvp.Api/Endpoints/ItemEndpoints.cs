using Microsoft.AspNetCore.Http.HttpResults;
using Mvp.Application.Common;
using Mvp.Application.Dtos;
using Mvp.Application.Services;

namespace Mvp.Api.Endpoints;

public static class ItemEndpoints
{
    public static IEndpointRouteBuilder MapItemEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/items").WithTags("Items");

        group.MapGet("/", GetAllAsync)
            .WithName("GetItems")
            .WithSummary("Получить список элементов с пагинацией");

        group.MapGet("/{id:guid}", GetByIdAsync)
            .WithName("GetItemById")
            .WithSummary("Получить элемент по id");

        group.MapPost("/", CreateAsync)
            .WithName("CreateItem")
            .WithSummary("Создать элемент");

        group.MapPut("/{id:guid}", UpdateAsync)
            .WithName("UpdateItem")
            .WithSummary("Обновить элемент");

        return app;
    }

    private static async Task<Ok<PagedResult<ItemDto>>> GetAllAsync(
        IItemService service,
        CancellationToken cancellationToken,
        int page = 1,
        int pageSize = 20)
    {
        var result = await service.GetAllAsync(page, pageSize, cancellationToken);

        return TypedResults.Ok(result.Value!);
    }

    private static async Task<Results<Ok<ItemDto>, NotFound<Error>>> GetByIdAsync(
        IItemService service,
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(id, cancellationToken);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value!)
            : TypedResults.NotFound(result.Error!);
    }

    private static async Task<Results<Created<ItemDto>, BadRequest<Error>, Conflict<Error>>> CreateAsync(
        IItemService service,
        CreateItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(request, cancellationToken);

        return result.Status switch
        {
            ResultStatus.Success => TypedResults.Created($"/api/items/{result.Value!.Id}", result.Value),
            ResultStatus.Conflict => TypedResults.Conflict(result.Error!),
            _ => TypedResults.BadRequest(result.Error!)
        };
    }

    private static async Task<Results<Ok<ItemDto>, NotFound<Error>, BadRequest<Error>, Conflict<Error>>> UpdateAsync(
        IItemService service,
        Guid id,
        UpdateItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(id, request, cancellationToken);

        return result.Status switch
        {
            ResultStatus.Success => TypedResults.Ok(result.Value!),
            ResultStatus.NotFound => TypedResults.NotFound(result.Error!),
            ResultStatus.Conflict => TypedResults.Conflict(result.Error!),
            _ => TypedResults.BadRequest(result.Error!)
        };
    }
}
