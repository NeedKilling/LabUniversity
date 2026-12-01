# MVP Backend — .NET 10 Minimal API

Универсальный CRUD-шаблон на Minimal API с Clean Architecture и PostgreSQL.
Сущность `Item` — демонстрационная, чтобы шаблон можно было переиспользовать под свою задачу.

## Структура

```
Mvp.slnx
├── src/
│   ├── Mvp.Domain/            сущности и абстракции, внешних зависимостей нет
│   ├── Mvp.Application/       DTO, Result, сервисы, DI
│   ├── Mvp.Infrastructure/    EF Core, DbContext, репозитории, миграции
│   └── Mvp.Api/               Program.cs, эндпоинты, конфигурация
└── tests/
    ├── Mvp.Application.Tests/ unit-тесты сервисов (БД не нужна)
    └── Mvp.Api.Tests/         интеграционные тесты через WebApplicationFactory (нужен Postgres)
```

Правило зависимостей: `Api → Infrastructure → Application → Domain`. Обратных ссылок нет.

## Требования

- .NET SDK 10.0
- PostgreSQL (проверено на 18)
- `dotnet-ef` 10.0.12 — `dotnet tool install --global dotnet-ef --version 10.0.12`

## Настройка

Строка подключения в репозитории не хранится. Создай базу и задай переменную окружения:

```bash
createdb -U postgres mvp_db
```

```bash
# разово в текущей сессии
export ConnectionStrings__Default="Host=localhost;Port=5432;Database=mvp_db;Username=postgres;Password=твой_пароль"

# или постоянно в Windows
setx ConnectionStrings__Default "Host=localhost;Port=5432;Database=mvp_db;Username=postgres;Password=твой_пароль"
```

Шаблон строки — в `.env.example`.

## Запуск

```bash
dotnet ef database update --project src/Mvp.Infrastructure/Mvp.Infrastructure.csproj
dotnet run --project src/Mvp.Api
```

Приложение поднимется на `http://localhost:5205` и `https://localhost:7156`.
Документация OpenAPI (только в Development): `http://localhost:5205/openapi/v1.json`.

## Эндпоинты

| Метод | Путь                                        | Ответ                                |
|-------|---------------------------------------------|--------------------------------------|
| GET   | `/api/items?page=1&pageSize=20`             | `200` — `PagedResult<ItemDto>`       |
| GET   | `/api/items/{id}`                           | `200` / `404`                        |
| POST  | `/api/items`                                | `201` + `Location` / `400` / `409`   |
| PUT   | `/api/items/{id}`                           | `200` / `400` / `404` / `409`        |
| GET   | `/health`                                   | `200` `Healthy` — проверяет и БД    |

Ошибки всегда в одном формате:

```json
{ "code": "conflict", "message": "Элемент с именем 'X' уже существует" }
```

`page` — от 1, `pageSize` — от 1 до 100.

Примеры:

```bash
curl -X POST http://localhost:5205/api/items \
  -H "Content-Type: application/json" \
  -d '{"name":"Первый","description":"Описание"}'

curl "http://localhost:5205/api/items?page=1&pageSize=20"
curl http://localhost:5205/api/items/<guid>
```

## Тесты

```bash
# unit — без БД
dotnet test tests/Mvp.Application.Tests

# интеграционные — нужен запущенный Postgres и ConnectionStrings__Default
dotnet test tests/Mvp.Api.Tests
```

`Mvp.Api.Tests` сам создаёт базу `mvp_db_test` (не трогая `mvp_db`) и применяет миграции.
Имена в тестах генерируются случайно, чтобы не ловиться на уникальный индекс.

## Как расширять на свою сущность

1. **Domain** — `MyEntity : IEntity<Guid>`, интерфейс `IMyEntityRepository : IRepository<MyEntity, Guid>`.
2. **Application** — DTO, `MyService : CrudService<MyEntity, MyDto, CreateMyRequest, UpdateMyRequest, Guid>`,
   реализовать `MapToDto`, `CreateEntity`, `ApplyToEntity` и нужные `Validate*Async`.
   CRUD-методы переписывать не нужно.
3. **Infrastructure** — `MyEntityConfiguration : IEntityTypeConfiguration<MyEntity>`,
   `MyRepository : RepositoryBase<MyEntity, Guid>, IMyEntityRepository`, регистрация в `DependencyInjection`.
4. **Api** — `MyEndpoints.MapMyEndpoints()` по образцу `ItemEndpoints`, вызов в `Program.cs`.

`CrudService` сам раздаёт `201`/`404`/`400`/`409` по статусу из `Result`.

## Заметки по реализации

- `Result<T>` вместо исключений: сервис возвращает статус, эндпоинт превращает его в HTTP-код.
- Хуки валидации возвращают `Result`, потому что проверка может дать и `400`, и `409`.
- `AppDbContextFactory` — design-time фабрика, чтобы `dotnet ef` работал без запуска API и без реальной строки подключения.
- `CreatedAt`/`UpdatedAt` проставляются в `AppDbContext.SaveChangesAsync`.
- `TreatWarningsAsErrors` включён в `Directory.Build.props`.
