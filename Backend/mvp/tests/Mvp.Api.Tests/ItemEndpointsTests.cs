using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Mvp.Application.Dtos;
using Mvp.Application.Common;

namespace Mvp.Api.Tests;

[Collection(ApiCollection.Name)]
public sealed class ItemEndpointsTests(MvpApiFactory factory)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetAllAsync_ПустаяТаблица_ВозвращаетПустойСписок()
    {
        var response = await _client.GetAsync("/api/items");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var page = await response.Content.ReadFromJsonAsync<PagedResult<ItemDto>>(JsonOptions);

        Assert.NotNull(page);
        Assert.Empty(page.Items);
        Assert.Equal(0, page.TotalCount);
    }

    [Fact]
    public async Task CreateAsync_ВалидныйЗапрос_Возвращает201ИLocation()
    {
        var name = UniqueName();

        var response = await _client.PostAsJsonAsync("/api/items", new CreateItemRequest(name, "описание"), JsonOptions);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var created = await response.Content.ReadFromJsonAsync<ItemDto>(JsonOptions);

        Assert.NotNull(created);
        Assert.Equal(name, created.Name);
        Assert.Equal("описание", created.Description);
        Assert.Equal($"/api/items/{created.Id}", response.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task CreateAsync_ДубликатИмени_Возвращает409()
    {
        var name = UniqueName();
        await _client.PostAsJsonAsync("/api/items", new CreateItemRequest(name, null), JsonOptions);

        var response = await _client.PostAsJsonAsync("/api/items", new CreateItemRequest(name, null), JsonOptions);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var error = await response.Content.ReadFromJsonAsync<Error>(JsonOptions);

        Assert.Equal("conflict", error!.Code);
    }

    [Fact]
    public async Task CreateAsync_ПустоеИмя_Возвращает400()
    {
        var response = await _client.PostAsJsonAsync("/api/items", new CreateItemRequest("  ", null), JsonOptions);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var error = await response.Content.ReadFromJsonAsync<Error>(JsonOptions);

        Assert.Equal("validation", error!.Code);
    }

    [Fact]
    public async Task GetByIdAsync_НесуществующийId_Возвращает404()
    {
        var response = await _client.GetAsync($"/api/items/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var error = await response.Content.ReadFromJsonAsync<Error>(JsonOptions);

        Assert.Equal("not_found", error!.Code);
    }

    [Fact]
    public async Task GetByIdAsync_СуществующийId_Возвращает200()
    {
        var name = UniqueName();
        var created = await CreateItemAsync(name);

        var response = await _client.GetAsync($"/api/items/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var item = await response.Content.ReadFromJsonAsync<ItemDto>(JsonOptions);

        Assert.Equal(created.Id, item!.Id);
        Assert.Equal(name, item.Name);
    }

    [Fact]
    public async Task GetByIdAsync_НеGuid_Возвращает404()
    {
        var response = await _client.GetAsync("/api/items/not-a-guid");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateAsync_СуществующийId_ОбновляетИВозвращает200()
    {
        var created = await CreateItemAsync(UniqueName());
        var newName = UniqueName();

        var response = await _client.PutAsJsonAsync(
            $"/api/items/{created.Id}",
            new UpdateItemRequest(newName, "новое описание"),
            JsonOptions);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updated = await response.Content.ReadFromJsonAsync<ItemDto>(JsonOptions);

        Assert.Equal(newName, updated!.Name);
        Assert.Equal("новое описание", updated.Description);
    }

    [Fact]
    public async Task UpdateAsync_НесуществующийId_Возвращает404()
    {
        var response = await _client.PutAsJsonAsync(
            $"/api/items/{Guid.NewGuid()}",
            new UpdateItemRequest(UniqueName(), null),
            JsonOptions);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetAllAsync_СПагинацией_ВозвращаетКорректныеМетаданные()
    {
        for (var i = 0; i < 3; i++)
        {
            await CreateItemAsync(UniqueName());
        }

        var response = await _client.GetAsync("/api/items?page=1&pageSize=2");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var page = await response.Content.ReadFromJsonAsync<PagedResult<ItemDto>>(JsonOptions);

        Assert.Equal(2, page!.Items.Count);
        Assert.Equal(3, page.TotalCount);
        Assert.Equal(2, page.TotalPages);
        Assert.True(page.HasNext);
        Assert.False(page.HasPrevious);
    }

    [Fact]
    public async Task GetAllAsync_НекорректныйPageSize_Возвращает400()
    {
        var response = await _client.GetAsync("/api/items?page=1&pageSize=1000");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task HealthAsync_Возвращает200()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    private async Task<ItemDto> CreateItemAsync(string name)
    {
        var response = await _client.PostAsJsonAsync("/api/items", new CreateItemRequest(name, null), JsonOptions);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<ItemDto>(JsonOptions))!;
    }

    private static string UniqueName() => $"item-{Guid.NewGuid():N}";
}
