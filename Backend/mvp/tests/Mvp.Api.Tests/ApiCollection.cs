namespace Mvp.Api.Tests;

/// <summary>
/// Одна общая фабрика на все API-тесты: приложение и схема БД поднимаются один раз,
/// тесты переиспользуют их. Изоляция достигается уникальными именами в данных.
/// </summary>
[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<MvpApiFactory>
{
    public const string Name = "api";
}
