using Mvp.Application.Common;

namespace Mvp.Application.Dtos;

public sealed record CreateItemRequest(string Name, string? Description);

public sealed record UpdateItemRequest(string Name, string? Description);

public sealed record ItemDto(Guid Id, string Name, string? Description, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

    public bool HasPrevious => Page > 1;

    public bool HasNext => Page < TotalPages;
}
