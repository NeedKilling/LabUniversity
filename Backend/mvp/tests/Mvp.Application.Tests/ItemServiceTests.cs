using Mvp.Application.Common;
using Mvp.Application.Dtos;
using Mvp.Application.Services;
using Mvp.Application.Tests.Fakes;

namespace Mvp.Application.Tests;

public sealed class ItemServiceTests
{
    private readonly FakeItemRepository _repository = new();
    private readonly ItemService _service;

    public ItemServiceTests() => _service = new(_repository, new FakeUnitOfWork(_repository));

    [Fact]
    public async Task CreateAsync_ВалидныйЗапрос_ВозвращаетDtoИСохраняет()
    {
        var result = await _service.CreateAsync(new CreateItemRequest("Первый", "Описание"));

        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value!.Id);
        Assert.Equal("Первый", result.Value.Name);
        Assert.Equal(1, _repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task CreateAsync_ПустоеИмя_ВозвращаетValidation()
    {
        var result = await _service.CreateAsync(new CreateItemRequest("   ", null));

        Assert.Equal(ResultStatus.Validation, result.Status);
        Assert.Equal(0, _repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task CreateAsync_ДубликатИмени_ВозвращаетConflict()
    {
        await _service.CreateAsync(new CreateItemRequest("Дубль", null));

        var result = await _service.CreateAsync(new CreateItemRequest("Дубль", null));

        Assert.Equal(ResultStatus.Conflict, result.Status);
        Assert.Equal(1, _repository.SaveChangesCallCount);
    }

    [Fact]
    public async Task GetByIdAsync_НесуществующийId_ВозвращаетNotFound()
    {
        var result = await _service.GetByIdAsync(Guid.NewGuid());

        Assert.Equal(ResultStatus.NotFound, result.Status);
    }

    [Fact]
    public async Task GetByIdAsync_СуществующийId_ВозвращаетDto()
    {
        var created = await _service.CreateAsync(new CreateItemRequest("Найденный", null));

        var result = await _service.GetByIdAsync(created.Value!.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal("Найденный", result.Value!.Name);
    }

    [Fact]
    public async Task UpdateAsync_НесуществующийId_ВозвращаетNotFound()
    {
        var result = await _service.UpdateAsync(Guid.NewGuid(), new UpdateItemRequest("Новое", null));

        Assert.Equal(ResultStatus.NotFound, result.Status);
    }

    [Fact]
    public async Task UpdateAsync_ТежеДанные_НеВозвращаетConflict()
    {
        var created = await _service.CreateAsync(new CreateItemRequest("Стабильный", null));

        var result = await _service.UpdateAsync(created.Value!.Id, new UpdateItemRequest("Стабильный", "Новое описание"));

        Assert.True(result.IsSuccess);
        Assert.Equal("Новое описание", result.Value!.Description);
    }

    [Fact]
    public async Task UpdateAsync_ИмяДругогоЭлемента_ВозвращаетConflict()
    {
        await _service.CreateAsync(new CreateItemRequest("Первый", null));
        var second = await _service.CreateAsync(new CreateItemRequest("Второй", null));

        var result = await _service.UpdateAsync(second.Value!.Id, new UpdateItemRequest("Первый", null));

        Assert.Equal(ResultStatus.Conflict, result.Status);
    }

    [Fact]
    public async Task GetAllAsync_НекорректнаяПагинация_ВозвращаетValidation()
    {
        var result = await _service.GetAllAsync(page: 0, pageSize: 20);

        Assert.Equal(ResultStatus.Validation, result.Status);
    }

    [Fact]
    public async Task GetAllAsync_Пагинация_ВозвращаетВернуюСтраницу()
    {
        for (var i = 1; i <= 5; i++)
        {
            await _service.CreateAsync(new CreateItemRequest($"Элемент {i}", null));
        }

        var result = await _service.GetAllAsync(page: 2, pageSize: 2);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value!.Items.Count);
        Assert.Equal(5, result.Value.TotalCount);
        Assert.Equal(3, result.Value.TotalPages);
        Assert.True(result.Value.HasPrevious);
        Assert.True(result.Value.HasNext);

        var lastPage = await _service.GetAllAsync(page: 3, pageSize: 2);

        Assert.True(lastPage.Value!.HasPrevious);
        Assert.False(lastPage.Value.HasNext);
    }
}
