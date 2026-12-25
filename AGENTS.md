# AGENTS.md — Контекст проекта RM

## Обзор проекта

**RM** — это ASP.NET Core Web API-приложение (.NET 10) для управления **видами работ** (WorkType), **единицами работ** (WorkUnit), **исполнителями договоров** (Performer) и **договорами ГПД** (ContractGpd). Приложение реализует CRUD-операции с сущностями и предоставляет REST API с пагинацией и валидацией.

Проект построен по слоистой архитектуре (Clean Architecture) с чётким разделением на уровни:
- **API-слой** (WebApi + Api)
- **BLL (Business Logic Layer)** — бизнес-логика
- **DAL (Data Access Layer)** — доступ к данным через репозитории и EF Core
- **Abstractions** — интерфейсы и общие сущности
- **Common** — общие утилиты и константы

Проект поддерживает **два бэкенд-хранилища**: MS SQL Server и PostgreSQL. Выбор СУБД определяется конфигурацией (`DataStorageType`).

**Стадия развития:** проект находится на начальном этапе. Архитектура закладывалась с расчётом на расширение — в будущем будут добавляться новые контроллеры, сущности и домены. Реализованы базовые функционалы для WorkType, WorkUnit, Performer и договоров ГПД (список договоров по исполнителю).

---

## Инфраструктура и Docker-окружение

Проект запускается на машине под управлением **Ubuntu**. Базы данных и вспомогательные сервисы работают в Docker-контейнерах.

### Docker Сеть
Все контейнеры подключены к пользовательской сети **`subd-net`**. Это позволяет им обращаться друг к другу по именам контейнеров, а не по `localhost`.

### Контейнеры
1.  **PostgreSQL**
    *   Имя контейнера: `postgresql-container`
    *   Порт: `5432`
    *   База данных: `postgres`
    *   Пользователь/пароль: хранятся в User Secrets (не публикуются)
2.  **MS SQL Server**
    *   Имя контейнера: `mssql-container`
    *   Порт: `1433`
3.  **MCP-сервер (Postgres MCP Pro)**
    *   Имя контейнера: `mcp-postgres`
    *   Порт: `8000` (SSE)
    *   Назначение: Обеспечивает доступ AI-агентов (Koda/Cursor) к базе данных.
    *   Подключение к БД: через сеть `subd-net` (хост `postgresql-container`).
4.  **MCP-сервер (MS SQL)**
    *   Имя контейнера: `mcp-mssql`
    *   Тип: stdio (`docker exec -i mcp-mssql dotnet Core.Infrastructure.McpServer.dll`)
    *   Назначение: доступ AI-агентов к MS SQL (`DbContracts`).
    *   Инструменты: `execute_query`, `list_tables`, `get_table_schema`, хранимые процедуры.

### Взаимодействие
Для подключения к БД из других сервисов (включая MCP-сервер) используйте имя хоста `postgresql-container`.

---

## Структура проекта

```
RM/
├── RM.sln                          # Решение (10 проектов)
├── RM.WebApi/                      # Главный веб-проект (ASP.NET Core 10)
│   ├── Controllers/                # REST-контроллеры (WorkType, WorkUnit, Performer, ContractGpd)
│   ├── Extensions/                 # Регистрация сервисов (DI)
│   ├── Filters/                    # Document-фильтры Swagger (EnumNamesDocumentFilter)
│   ├── Mapping/                    # AutoMapper-профили и кастомные мапперы API
│   ├── Middleware/                 # Кастомный мидлвар (ErrorHandlingMiddleware)
│   ├── Pages/                      # Razor Pages (базовая страница)
│   ├── Properties/                 # launchSettings.json
│   ├── wwwroot/                    # Статические файлы (Swagger UI)
│   ├── Startup.cs                  # Конфигурация приложения (Startup-паттерн)
│   ├── Program.cs                  # Точка входа (minimal hosting)
│   └── appsettings*.json           # Конфигурация (Dev/Prod)
├── RM.Api/                         # Клиентская библиотека для потребления API (netstandard2.0)
│   ├── Constants/                  # Внутренние константы клиента (имя HttpClient, таймаут)
│   ├── DTOs/                       # Request/Response DTO (подпапки Requests/Responses)
│   ├── Enums/                      # Enum-модели клиента (GenderEnum)
│   ├── Extensions/                 # ServiceCollectionExtensions (AddRmWebApi)
│   ├── GeneratedApiClients/        # Сгенерированный NSwag клиент (commit-ится в репозиторий)
│   ├── Mapping/Extensions/         # Мапперы DTO
│   ├── Polyfills/                  # Polyfill-атрибуты для netstandard2.0 (required members)
│   ├── Services/                   # API-сервисы (typed HttpClient)
│   ├── Scripts/                    # generate-client.sh
│   ├── nswag.json                  # Конфигурация NSwag
│   └── OpenApiSpecs/               # OpenAPI spec (RmWebApi.v1.json)
├── RM.BLL/                         # Бизнес-логика
│   ├── Services/                   # Реализации сервисов (WorkType, WorkUnit, Performer, ContractGpd)
│   ├── Validators/                 # FluentValidation валидаторы
│   ├── Mapping/                    # AutoMapper-профили BLL
│   ├── Exceptions/                 # Кастомные исключения (Conflict, DataNotFound)
│   └── Extensions/                 # Расширения BLL
├── RM.BLL.Abstractions/            # Интерфейсы BLL
│   ├── Services/                   # IWorkTypeService, IWorkUnitService, IPerformerService, IContractGpdService
│   ├── Models/                     # DTO модели (creation/updation/pagination)
│   ├── Enums/                      # Enum-модели (GenderEnum)
│   ├── Validators/                 # Интерфейсы валидаторов
│   └── Errors/                     # Абстракции ошибок
├── RM.DAL/                         # Data Access Layer (общий)
│   ├── DbContexts/                 # ContractGpdDbContextBase
│   ├── Repositories/               # Реализации репозиториев
│   ├── Mapping/                    # AutoMapper-профили DAL
├── RM.DAL.Abstractions/            # Интерфейсы DAL
│   ├── Entities/                   # WorkTypeEntity, WorkUnitEntity, WorkTypeShortEntity, PerformerEntity, ContractGpdEntity
│   └── Repositories/               # IWorkTypeRepository, IWorkUnitRepository, IPerformerRepository, IContractGpdRepository
├── RM.DAL.MsSql/                   # Реализация EF Core для MS SQL Server
│   └── DbContexts/                 # ContractGpdDbContext (SqlServer)
├── RM.DAL.PostgreSql/              # Реализация EF Core для PostgreSQL
│   └── DbContexts/                 # ContractGpdDbContext (Npgsql)
├── RM.Common/                      # Общие утилиты
│   ├── Constants/                  # DatabaseConstants, ApiConstants, HttpConstants
│   └── Helpers/                    # Утилиты (ConfigurationHelper)
└── RM.BLL.Tests/                   # xUnit тесты (BLL)
    ├── Services/                   # Тесты сервисов: <Сервис>/<Метод>/<Метод>Tests.cs + <Метод>TestCases.cs
    └── TestSupport/                # Моки и поддержка (Constants: имена методов репозиториев, номера вызовов)
```

---

## Технологии и зависимости

### Фреймворк
- **.NET 10** (net10.0)
- **ASP.NET Core** (Web API + Razor Pages)
- **RM.Api** — **netstandard2.0** (для потребления из .NET Framework 4.6.1+, включая 4.8)

### ORM / Данные
- **Entity Framework Core 10.0.15**
- **Microsoft.EntityFrameworkCore.SqlServer 10.0.15** (MS SQL)
- **Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4** (PostgreSQL)

### Маппинг
- **AutoMapper 17.0.0**
- Собственные интерфейсы мапперов (`IMapper<TFrom, TTo>`)

### Валидация
- **FluentValidation 12.2.0**

  Используется основной пакет, а не `FluentValidation.AspNetCore` (11.3.1 —
  последняя версия того, развития нет). MVC-обвязка из AspNetCore-пакета в проекте
  не применялась: валидаторы регистрируются вручную через `AddSingleton` в
  `ServiceCollectionExtensions.RegisterValidators`, а ошибки пробрасываются
  собственными исключениями `RM.BLL.Exceptions.ValidationException` /
  `ValidationAggregationException` в `ErrorHandlingMiddleware`.

  Валидаторы моделей реализуют `IAbstractValidator<T>` и вызывают
  `ValidateAndThrowCustomAsync` из `RM.BLL.Extensions.ValidatorExtensions`.
  Зарегистрированные валидаторы: `PageOptionsValidator`, `WorkTypeNameValidator`,
  `WorkTypeUpdationModelValidator`, `PerformerCreationModelValidator`,
  `PerformerUpdationModelValidator`.

  **Правила `PerformerCreationModelValidator`** (длины взяты из фактической схемы
  таблицы `Performers`):

  | Поле | Правило |
  |------|---------|
  | `Creator` | не пустое, ≤ 255 (`varchar(255)`) |
  | `Snils` | не пустое, ровно 11 (`char(11)`) |
  | `Inn` | если задано — ровно 12 (`char(12)`, nullable) |
  | `Surname`, `Name`, `Patronymic` | не пустые, ≤ 250 (`varchar(250)`) |
  | `Gender` | должно входить в `GenderEnum` |
  | `PassportSeries` | не пустая, ровно 4 (`char(4)`) |
  | `PassportNumber` | не пустой, ровно 6 (`char(6)`) |
  | `PassportDepartmentCode` | не пустой, ровно 6 (`char(6)`) |
  | `PassportIssuePlace`, `PassportBirthPlace`, `PassportRegistrationPlace` | не пустые, ≤ 500 (`varchar(500)`) |
  | `PassportBirthDate` | не в будущем |
  | `PassportIssueDate` | не в будущем и не раньше `PassportBirthDate` |

  **`PerformerUpdationModelValidator`** повторяет правила `PerformerCreationModelValidator`,
  но вместо `Creator` проверяет `Editor` (не пустое, ≤ 255), а дополнительно требует
  непустой `Id` (`NotEmpty`).

  Ошибки валидации возвращаются как `422 Unprocessable Entity` (`ValidationProblemDetails`).

  **Бизнес-правила (не валидация полей).** Проверки, зависящие от состояния БД,
  выполняются в сервисах (а не в FluentValidation-валидаторах) и бросают собственные
  исключения: `ConflictException` → `409 Conflict` (например, обновление неактуальной
  версии исполнителя), `BusinessRuleException` → `422 Unprocessable Entity` с
  `ProblemDetails` и кодом `business_rule` (семантическая ошибка корректного запроса,
  например обновление исполнителя без изменения данных — новая версия не создаётся).
  Маппинг исключений в HTTP-статусы — `ErrorHandlingMiddleware.MapException`.

  **Важно про `FieldName`:** в `ValidationException.FieldName` попадает `PropertyName`
  из FluentValidation — это **имя C#-свойства** (`Snils`, `Surname`, `PassportNumber` и т.д.),
  а не значение из `WithName(...)`. `WithName(...)` подставляет русское название только
  в текст сообщения (`{PropertyName}`). На это опираются тесты невалидных сценариев:
  ожидаемое поле задаётся через `nameof(...)`.

### Документация API
- **Swashbuckle.AspNetCore 11.0.1** (+ Swashbuckle.AspNetCore.Annotations)

  Версия 11.0.1 (а не 10.3.1) выбрана потому, что она поддерживает net10.0 и зависит
  от `Microsoft.OpenApi` 3.11.0, в которой CVE-2026-49451 (stack overflow на
  циклических `$ref`) уже исправлена. Версии 10.x требовали `Microsoft.OpenApi` 2.7.5
  (исправлена в 2.7.5), но 11.x — свежее и не требует обходных путей.

  **Важно (Swashbuckle 11 / Microsoft.OpenApi 3.x):** обычные schema-фильтры
  (`ISchemaFilter`) для enum-типов **не вызываются** — используется document-фильтр
  `EnumNamesDocumentFilter`, который находит схемы с enum-значениями в
  `components.schemas`, сопоставляет их с CLR-перечислениями по имени схемы
  и добавляет `x-enumNames` (например, `["Male", "Female"]`).

### Тестирование
- **xUnit 2.9.3**
- **Moq 4.21.0**
- **xunit.runner.visualstudio 4.0.2**
- **coverlet.collector 10.1.1**
- **Microsoft.NET.Test.Sdk 18.12.0**

### Клиент API
- **NSwag** — генерация typed HTTP-клиента из OpenAPI spec

### Внутренние пакеты-обёртки (Infrastructure.*)
- `Infrastructure.AspNetCore 1.0.1` — базовый Startup, Swagger
- `Infrastructure.Mapping.AutoMapper 2.0.0` — маппер `IMapper<TFrom, TTo>`
- `Infrastructure.Disposable 1.0.1` — `DisposableBase`
- `Infrastructure.EntityFramework 1.0.4` — `DbContextBase`
- `Infrastructure.Shared 1.0.6` — общие утилиты
- `Infrastructure.Testing 1.0.5` / `Infrastructure.Testing.XUnit 1.0.2` — тестовые утилиты
- `IdentityWebApp.Api 3.2.1` — интеграция с Identity

### Настройки проекта
- `<Nullable>enable</Nullable>` — во всех проектах
- `<UserSecretsId>` — для dev-конфигурации (секреты)
- `<GenerateDocumentationFile>true</GenerateDocumentationFile>` — XML-документация

---

## Сборка и запуск

### Сборка
```bash
cd RM
dotnet build RM.sln
```

### Запуск
```bash
cd RM/RM.WebApi
dotnet run
```

### Запуск с профилем Development (с user secrets)
```bash
cd RM/RM.WebApi
dotnet run --environment Development
```

### Тесты
```bash
cd RM/RM.BLL.Tests
dotnet test
```

### Организация тестов (RM.BLL.Tests)

Тесты BLL написаны на **xUnit 2.9.3** + **Moq 4.21.0**. Репозитории в тестах мокаются, AutoMapper-профили проверяются на реальную конфигурацию (конструктор фикстуры вызывает `config.AssertConfigurationIsValid()`).

#### Структура
Каждый сервис имеет фикстуру (`<Service>ServiceFixture.cs`) и компаратор (`<Service>ModelEqualityComparer.cs`):

```
RM.BLL.Tests/
├── Services/
│   ├── WorkUnitService/
│   │   ├── GetAllAsync/
│   │   │   ├── GetAllAsyncTests.cs             # Тесты для метода
│   │   │   └── GetAllAsyncTestCases.cs         # TheoryData сценариев
│   │   ├── GetByIdAsync/
│   │   │   ├── GetByIdAsyncTests.cs
│   │   │   └── GetByIdAsyncTestCases.cs
│   │   ├── WorkUnitServiceFixture.cs           # Моки репозитория + сервис + маппер
│   │   └── WorkUnitModelEqualityComparer.cs    # IEqualityComparer для сравнения результатов
│   ├── WorkTypeService/
│   │   ├── GetAllAsync/
│   │   ├── GetByIdAsync/
│   │   ├── CreateAsync/
│   │   ├── UpdateAsync/
│   │   ├── DeleteAsync/
│   │   ├── WorkTypeServiceFixture.cs
│   │   └── WorkTypeModelEqualityComparer.cs
│   ├── PerformerService/
│   │   ├── GetAllAsync/
│   │   ├── GetByIdAsync/
│   │   ├── CreateAsync/
│   │   ├── UpdateAsync/
│   │   ├── DeleteAsync/
│   │   ├── PerformerServiceFixture.cs
│   │   └── PerformerModelEqualityComparer.cs
│   └── ContractGpdService/
│       ├── GetAllAsync/
│       ├── GetByPerformerIdAsync/
│       ├── ContractGpdServiceFixture.cs
│       └── ContractGpdModelEqualityComparer.cs
├── TestSupport/
│   └── Constants/
│       ├── RepositoryMethodNames.cs            # Константы имён методов репозиториев
│       └── StubSequenceConstants.cs            # First / Second / Third для stub‑порядка
└── Usings.cs                                   # global using Xunit
```

#### Фикстура
Каждая фикстура создаёт `Mapper`, регистрирует AutoMapper-профили BLL, вызывает `AssertConfigurationIsValid()`, создаёт маппер `IMapper<TFrom, TTo>` (обёртка над AutoMapper) и мок репозитория:

```csharp
public class WorkUnitServiceFixture
{
    public Mock<IWorkUnitRepository> WorkUnitRepositoryMock { get; }
    public IWorkUnitService WorkUnitService { get; }
    public IEqualityComparer<WorkUnitModel?> WorkUnitModelEqualityComparer { get; }

    public WorkUnitServiceFixture()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<WorkUnitMappingProfile>();
        },
        NullLoggerFactory.Instance);

        config.AssertConfigurationIsValid();
        var mapper = config.CreateMapper();
        var workUnitMapper = new Mapper<WorkUnitEntity, WorkUnitModel>(mapper);

        WorkUnitRepositoryMock = new Mock<IWorkUnitRepository>();
        WorkUnitModelEqualityComparer = new WorkUnitModelEqualityComparer();
        WorkUnitService = new BLL.Services.WorkUnitService(WorkUnitRepositoryMock.Object, workUnitMapper);
    }
}
```

#### Тестовые сценарии
Сценарии определяются в статических `TheoryData`-пропертих `*TestCases.cs`:

- **Одиночный результат** (`TestCaseWithStubs<TInput, TOutput>`): `InputData`, `OutputData`, `StubOutputs` (словарь заглушек), `ScenarioNumber`, `Description`.
- **Коллекция** (`TestCaseResultWithStubs<TOutput>`): `OutputData` — коллекция, `StubOutputs` — заглушки.
- **Исключения** (`TheoryData<Exception>`): просто список исключений для проверки ретроя.

#### Заглушки (StubOutputs)
Заглушки связываются с ожидаемым вызовом через `StubOutputKey` + `StubSequenceConstants`:

```csharp
[StubOutputKey(RepositoryMethodNames.WorkUnitRepository.GetByIdAsync, StubSequenceConstants.First)]
= new StubOutput
{
    OutputData = new WorkUnitEntity { Id = 1, Name = "Test" },
    ExpectedType = typeof(WorkUnitEntity)
}
```

Константы имён методов (`RepositoryMethodNames`) используются вместо магических строк:
```csharp
RepositoryMethodNames.WorkUnitRepository.GetByIdAsync  // "IWorkUnitRepository.GetByIdAsync"
```

Нумерация вызовов (`StubSequenceConstants.First / Second / Third`) нужна, когда в одном сценарии метод репозитория вызывается несколько раз.

#### Типовой тест
```csharp
public class GetByIdAsyncTests : BaseTest<WorkUnitServiceFixture>
{
    public GetByIdAsyncTests(WorkUnitServiceFixture fixture) : base(fixture) {}

    [Theory]
    [MemberData(nameof(GetByIdAsyncTestCases.SuccessTestCases), MemberType = typeof(GetByIdAsyncTestCases))]
    public async Task SucceedsForValidInput(TestCaseWithStubs<short, WorkUnitModel?> testCase)
    {
        // 1. Извлечь заглушку и подменить результат репозитория
        var stubOutput = testCase.StubOutputs[new StubOutputKey(
            RepositoryMethodNames.WorkUnitRepository.GetByIdAsync, StubSequenceConstants.First)];
        var stubData = stubOutput.GetOutputData<WorkUnitEntity>();
        _fixture.WorkUnitRepositoryMock.Setup(p => p.GetByIdAsync(It.IsAny<short>()))
                                       .ReturnsAsync(stubData);

        // 2. Вызвать метод сервиса
        var result = await _fixture.WorkUnitService.GetByIdAsync(testCase.InputData);

        // 3. Сравнить результат
        Assert.Equal(result, testCase.OutputData, _fixture.WorkUnitModelEqualityComparer);
    }
}
```

#### Проверка проброса исключений
```csharp
[Theory]
[MemberData(nameof(GetAllAsyncTestCases.ErrorTestCases), MemberType = typeof(GetAllAsyncTestCases))]
public async Task RethrowsRepositoryException(Exception expectedException)
{
    _fixture.WorkUnitRepositoryMock.Setup(p => p.GetAllAsync()).Throws(expectedException);

    var thrown = await Assert.ThrowsAnyAsync<Exception>(_fixture.WorkUnitService.GetAllAsync);
    Assert.Same(expectedException, thrown);
    Assert.Equal(expectedException.Message, thrown.Message);
}
```

#### Коллекции
Для сравнения коллекций используется `AssertHelper.CollectionEqual(result, expected, comparer)`.

#### Проверка валидации (невалидные сценарии)
Невалидные сценарии `CreateAsync` / `UpdateAsync` описаны в
`CreateAsyncTestCases.UnSuccessTestCases` / `UpdateAsyncTestCases.UnSuccessTestCases`
через локальные типы `PerformerCreationInvalidCase` / `PerformerUpdationInvalidCase`
(`InputData` + `ExpectedFieldName`).
Тест проверяет не только тип исключения, но и **поле**, по которому оно возникло:

```csharp
var failedFieldNames = exception switch
{
    ValidationException ve => [ve.FieldName],
    ValidationAggregationException vae => vae.InnerValidationExceptions
                                              .Select(e => e.FieldName).ToArray(),
    _ => []
};
Assert.Contains(testCase.ExpectedFieldName, failedFieldNames);
```

`ExpectedFieldName` задаётся через `nameof(PerformerCreationModel.X)` /
`nameof(PerformerUpdationModel.X)` (см. примечание про `FieldName` в разделе
«Валидация»). Дополнительно проверяется, что при ошибке валидации
`IPerformerRepository.CreateAsync` / `UpdateAsync` не вызывается (`Times.Never`).
Успешные сценарии включают граничные значения длин (255/250/500) и пустой `Inn`.

> ⚠️ `BaseTest<TFixture>` из `Infrastructure.Testing.XUnit` реализует
> `IClassFixture<TFixture>` — мок репозитория один на весь класс тестов, и порядок
> выполнения тестов внутри класса не гарантирован. Поэтому невалидные тесты перед
> `Act` вызывают `_fixture.<Service>RepositoryMock.Reset()`, чтобы проверка
> `Times.Never` не зависела от вызовов, оставшихся от успешных сценариев.

### Публикация
```bash
cd RM/RM.WebApi
dotnet publish -c Release -o publish
```

---

## Конфигурация

### Переменные окружения
- **DataStorageType** — тип хранилища: `"MSSQL"` или `"PostgreSQL"` (по умолчанию из `appsettings.json`: `"PostgreSQL"`)
- **ConnectionStrings:MsSqlDbContractConnection** — строка подключения к MS SQL
- **ConnectionStrings:PostgreDbContractConnection** — строка подключения к PostgreSQL

### Файлы конфигурации
- `appsettings.json` — базовая конфигурация
- `appsettings.Development.json` — настройки для dev
- `appsettings.Production.json` — настройки для prod
- **User Secrets** — для локальной разработки (строки подключения и чувствительные данные)

---

## Архитектура и зависимости между проектами

```
RM.WebApi
  ├── RM.Api              (клиентская библиотека)
  ├── RM.BLL.Abstractions (интерфейсы)
  ├── RM.BLL              (бизнес-логика)
  ├── RM.DAL.Abstractions (сущности + интерфейсы репозиториев)
  ├── RM.DAL              (базовые репозитории)
  ├── RM.DAL.MsSql        (контекст для MS SQL)
  ├── RM.DAL.PostgreSql   (контекст для PostgreSQL)
  └── RM.Common           (константы)

Зависимости идут "вверх":
  WebApi → Api, BLL, DAL, DAL.MsSql, DAL.PostgreSql
  BLL → BLL.Abstractions, DAL.Abstractions
  DAL → DAL.Abstractions
  DAL.MsSql → DAL
  DAL.PostgreSql → DAL
```

### Слои

1. **WebApi** — точка входа. Контроллеры, Startup, DI-регистрация, Swagger, мидлвары.
2. **Api** — клиентская библиотека с typed HttpClient для потребления этого же API внешними сервисами.
3. **BLL** — бизнес-логика. Сервисы (WorkTypeService, WorkUnitService, PerformerService, ContractGpdService), валидаторы (FluentValidation), мапперы.
4. **DAL.Abstractions** — сущности (WorkTypeEntity, WorkUnitEntity, PerformerEntity) и интерфейсы репозиториев.
5. **DAL** — базовые DbContext и реализации репозиториев.
6. **DAL.MsSql / DAL.PostgreSql** — конкретные EF Core DbContext'ы для нужной СУБД.
7. **Common** — константы (DatabaseConstants, ApiConstants).

---

## Управление клиентами API (RM.Api)

Для генерации typed HTTP-клиента из OpenAPI spec:

```bash
cd RM/RM.Api/Scripts
./generate-client.sh
```

Скрипт (самодостаточен, не требует глобальной установки NSwag):
1. Определяет установленную major-версию .NET и подбирает runtime NSwag (`Net80`/`Net90`/`Net100`)
2. Восстанавливает .NET tools из локального манифеста `RM.Api/.config/dotnet-tools.json`
3. Генерирует клиент из `OpenApiSpecs/RmWebApi.v1.json` через `dotnet tool run nswag`
4. Результат записывается в `GeneratedApiClients/RmWebApiClient.cs`
5. Возвращает `nswag.json` в исходное состояние

Сгенерированный клиент **хранится в репозитории** (исключён из `.gitignore`),
поэтому для сборки решения генерация не требуется — скрипт запускают только
при изменении OpenAPI-спецификации.

**Почему `runtime` не зафиксирован в `nswag.json`:** NSwag отказывается выполнять
конфиг, чей `runtime` отличается от runtime процесса (например, `Net90` под
тулчейном `net10.0`), а параметр `/runtime:` команда `nswag run` не принимает.
Поэтому значение `runtime` временно добавляется скриптом и удаляется после генерации.

### Имена значений enum в сгенерированном клиенте (x-enumNames)

По умолчанию Swashbuckle 10 сериализует enum в OpenAPI-спецификации только числами
(`"enum": [0, 1]`), из-за чего NSwag генерирует члены enum с именами `_0`, `_1`.
Настройки в `nswag.json` для этого нет — имена значений передаются через
расширение `x-enumNames` в самой спецификации.

Решение — document-фильтр `RM.WebApi/Filters/EnumNamesDocumentFilter.cs`,
зарегистрированный в `AddSwaggerDocumentation()` (ServiceCollectionExtensions):

```csharp
options.DocumentFilter<EnumNamesDocumentFilter>();
```

Фильтр после генерации спецификации находит схемы с enum-значениями в
`components.schemas`, сопоставляет их с CLR-перечислениями **по имени схемы**
и добавляет `x-enumNames` (например, `["Male", "Female"]`).

**Важно (Swashbuckle 10 / Microsoft.OpenApi 2.x):** обычные schema-фильтры
(`ISchemaFilter`) для enum-типов **не вызываются** — поэтому используется именно
document-фильтр.

**Полный процесс после добавления нового enum (2 шага, выполняются вручную):**
1. Запустить API и сохранить `/swagger/v1/swagger.json` → `RM.Api/OpenApiSpecs/RmWebApi.v1.json`
2. Запустить `RM.Api/Scripts/generate-client.sh`

**Что работает автоматически:** nullable enum, enum в коллекциях, `[Flags]`.

**Ограничения:**
- Сопоставление идёт по имени типа: enum-типы должны иметь **уникальные имена**
  в рамках решения (принято соглашение — суффикс `Enum`, например `GenderEnum`).
  При двух enum с одинаковым именем фильтр возьмёт первый попавшийся.
- Не сработает для nested enum (вложенного в класс) и при кастомном
  `SchemaIdSelector`, переименовывающем схемы.

### Публикация NuGet-пакетов

Клиентская библиотека **RM.Api** (v2.7.0) упаковывается как единый NuGet-пакет, не имеющий зависимостей от внутренних проектов решения. Все константы, ранее вынесенные в `RM.Common`, инкапсулированы внутри `RM.Api`.

| Пакет | ID | Зависимости в nuspec |
|-------|----|----------------------|
| RM.Api | `RM.Api` | `Microsoft.Extensions.Http`, `System.Text.Json` |

Настройки упаковки (`PackageId`, `Version`, `Authors`, `PackageLicenseExpression`,
`PackageReadmeFile`, `GenerateDocumentationFile`, `IncludeSymbols`) находятся
в `RM.Api.csproj`.

```bash
cd RM
dotnet pack RM.Api/RM.Api.csproj -c Release
```

Пакет и `.snupkg` (символы) создаются в `bin/Release/`.

**Важно:** `RmWebApiClient` и модели из `GeneratedApiClients/` объявлены как `internal`
(настройка `typeAccessModifier` в `nswag.json`), поэтому они **не попадают в публичный
API пакета** — внешние потребители используют только `IWorkTypeService`,
`IWorkUnitService`, `IPerformerService`, `IContractGpdService` и DTO из `RM.Api.DTOs`.

Все четыре сервиса регистрируются методом `AddRmWebApi`. `IPerformerService` поддерживает
`GetAllAsync`, `GetByIdAsync`, `CreateAsync` (возвращает `Guid` созданного исполнителя,
с версии `RM.Api` 2.3.0), `UpdateAsync` (с версии `RM.Api` 2.4.0; с версии `RM.Api` 2.8.0
возвращает `Guid` новой версии исполнителя) и `DeleteAsync`
(логическое удаление с параметром `editor`, с версии `RM.Api` 2.7.0).
`IContractGpdService` поддерживает `GetAllAsync` (список всех договоров ГПД
с пагинацией, с версии `RM.Api` 2.6.0) и `GetByPerformerIdAsync` (список договоров ГПД
исполнителя с пагинацией, с версии `RM.Api` 2.5.0).

**System.Text.Json** добавлен как явная зависимость, потому что на .NET Standard 2.0 этот пакет не включён в платформу — он необходим сгенерированному клиенту для сериализации/десериализации JSON.

**При изменении контракта API** обновляйте `Version` в `RM.Api.csproj` перед упаковкой.

---

## Стиль кодирования и практики

- **C# с включённым Nullable context** — все проекты используют `<Nullable>enable</Nullable>`
- **ImplicitUsings** — включены в нескольких проектах
- **Constructor injection** — все зависимости передаются через конструктор с `ArgumentNullException.ThrowIfNull`
- **Async/await** — все сервисные методы асинхронные
- **Disposal pattern** — сервисы наследуются от `DisposableBase`, реализуют `IDisposable` и `IAsyncDisposable`
- **Валидация** — FluentValidation валидаторы с методом `ValidateAndThrowAsync`
- **Конфликты и исключения** — кастомные исключения (`ConflictException`, `DataNotFoundException`, `BusinessRuleException`)
- **Swagger Annotations** — используются атрибуты для документирования API
- **Слоистая DI-регистрация** — все сервисы регистрируются в `ServiceCollectionExtensions`
- **Типы возврата коллекций** — контроллеры возвращают `IReadOnlyList<T>` с материализацией LINQ (`ToList()`) внутри action; BLL-сервисы и DAL-репозитории возвращают `IReadOnlyCollection<T>` (без индексации); `IEnumerable<T>` для возврата данных не используется

---

## Ключевые домены

### WorkType (Вид работы)
- `Id` (Guid) — идентификатор
- `Name` (string) — название
- `WorkUnitId` (short?, FK) — ссылка на единицу работы
- `WorkUnit` (Navigation) — навигация на единицу работы

### WorkUnit (Единица работы)
- `Id` (short) — идентификатор
- `Name` (string) — название единицы работы (макс. 50 символов)
- Используется для привязки единиц измерения к видам работ
- Поддерживается получение по ИД: `GET /api/work-unit/{workUnitId:int}` (`GetByIdAsync` во всех слоях: контроллер → BLL → репозиторий), с версии `RM.Api` 2.1.0 — и в клиентской библиотеке

### Performer (Исполнитель договора)
- `Id` (Guid) — идентификатор версии записи
- `EntityId` (Guid) — идентификатор истории исполнителя (все версии одного человека связаны через `EntityId`)
- `CreateDate` (DateTimeOffset) — дата создания версии (хранится как `timestamptz` в PostgreSQL / `datetimeoffset` в MS SQL)
- `EditDate` (DateTimeOffset?) — дата закрытия версии: `null` — актуальная версия, заполнено — устаревшая (или логически удалённая)
- `Creator` (string) — создатель
- `Editor` (string?) — редактор (заполняется при закрытии версии: при обновлении или логическом удалении)
- `Snils` (string) — СНИЛС
- `Inn` (string?) — ИНН
- `Surname` (string) — фамилия
- `Name` (string) — имя
- `Patronymic` (string) — отчество
- `Gender` (int) — пол
- `PassportNumber` (string) — номер паспорта
- `PassportSeries` (string) — серия паспорта
- `PassportIssuePlace` (string) — место выдачи паспорта
- `PassportIssueDate` (DateOnly) — дата выдачи паспорта (календарная дата, тип `date` в БД)
- `PassportDepartmentCode` (string) — код подразделения
- `PassportBirthPlace` (string) — место рождения
- `PassportBirthDate` (DateOnly) — дата рождения (календарная дата, тип `date` в БД)
- `PassportRegistrationPlace` (string) — место регистрации

> **Важно про типы дат:** внутри сервера (DAL/BLL) паспортные даты — `DateOnly`,
> а моменты создания/редактирования — `DateTimeOffset`. Наружу (DTO `RM.Api`,
> netstandard2.0) контракт остаётся прежним: `DateTime` для всех дат и
> `DateTimeOffset` в сгенерированном клиенте. Конвертация `DateOnly` ↔ `DateTime`
> выполняется в AutoMapper-профилях `RM.WebApi/Mapping/Profiles`.
> `DateOnly` недоступен в netstandard2.0, поэтому в `RM.Api` он не используется.

> **Версионирование (SCD Type 2):** исполнители хранятся как история версий, связанных
> через `EntityId`. Актуальная версия — та, у которой `EditDate IS NULL` (на историю
> приходится ровно одна). При обновлении создаётся новая версия (новый `Id`, тот же
> `EntityId`), а предыдущая закрывается (`EditDate` + `Editor`); `PUT` возвращает
> `Guid` новой версии, чтобы вызывающая сторона могла привязывать новые договоры к
> актуальной записи. В той же транзакции непринятые договоры (`HoldingDate IS NULL`)
> старой версии переводятся на новую версию (`PerformerId = newVersion.Id`), а принятые
> (`HoldingDate IS NOT NULL`) остаются привязаны к старой версии. Список
> `GET /api/performer/all` отдаёт только актуальные версии. Обновление по ИД
> неактуальной версии возвращает `409 Conflict`. `DELETE` — логический: проставляет
> `EditDate`/`Editor` на текущей версии, физическая запись сохраняется, поэтому
> договоры, ссылающиеся на любую версию исполнителя, остаются целыми.

### ContractGpd (Договор ГПД)
- `Id` (Guid) — идентификатор
- `Number` (string) — номер договора
- `SigningDate` (DateOnly) — дата подписания (календарная дата, тип `date` в БД)
- `HoldingDate` (DateOnly?) — дата принятия
- `ProxyDate` (DateOnly) — дата доверенности
- `PaymentSum` (decimal) — сумма платежа
- `PerformerId` (Guid, FK) — ссылка на исполнителя договора (`Performers.Id`, `ON DELETE CASCADE`)
- `ShopId` (int), `ShopName` (string?), `ShopAddress` (string) — данные магазина
- `Confidant` (string?) — доверенное лицо
- `CompanyId` (int), `CompanyName`, `CompanyAddress`, `CompanyInnAndKpp` (string?),
  `CompanyAccountNumber` (string?), `CompanyAccountBank` (string?),
  `CompanyCorrespondentAccountNumber` (string?), `CompanyBik` (string?),
  `CompanyOgrn` (string?) — данные компании
- `ContractGpdId` (Guid?, self-FK) — ссылка на связанный договор (`ContractGpds.Id`)
- `StartDate` / `EndDate` (DateOnly) — срок действия договора
- `PaymentDate` (DateOnly?) — дата платежа
- `Place` (string) — место договора
- `OriginalReceived` (bool) — признак получения оригинала
- Пока поддерживается только чтение: список всех договоров с пагинацией
  (`GET /api/contract-gpd/all`) и список договоров исполнителя с пагинацией
  (`GET /api/contract-gpd/performer/{performerId:guid}`); CRUD-операции не реализованы

### CRUD операции
#### WorkType (`api/work-type`)
- `GET /api/work-type/all` — получить список (с пагинацией)
- `GET /api/work-type/{workTypeId:guid}` — получить по ID
- `POST /api/work-type` — создать
- `PUT /api/work-type` — обновить
- `DELETE /api/work-type/{workTypeId:guid}` — удалить

#### WorkUnit (`api/work-unit`)
- `GET /api/work-unit` — получить список
- `GET /api/work-unit/{workUnitId:int}` — получить по ID (с версии 2.1.0)

#### Performer (`api/performer`)
- `GET /api/performer/all` — получить список актуальных версий (с пагинацией)
- `GET /api/performer/{performerId:guid}` — получить по ID
- `POST /api/performer` — создать; возвращает `Guid` созданного исполнителя
- `PUT /api/performer` — обновить; ИД исполнителя передаётся в теле запроса;
  создаётся новая версия (метод возвращает `Guid` новой версии),
  неактуальная версия даёт `409 Conflict`, отсутствие изменений данных — `422`
  с кодом `business_rule` (`BusinessRuleException`, новая версия не создаётся)
- `DELETE /api/performer/{performerId:guid}?editor=...` — логически удалить
  (проставляет `EditDate`/`Editor`); параметр `editor` — пользователь, выполнивший удаление

> При создании BLL-сервис сам заполняет `Id` (новый `Guid`), `EntityId` (равен `Id`)
> и `CreateDate` (`DateTimeOffset.UtcNow`). При обновлении создаётся новая версия
> (новый `Id`, тот же `EntityId`), а предыдущая закрывается (`EditDate` + `Editor`);
> `Creator`, `EntityId` и `CreateDate` неизменяемы. Если данные не изменились
> (сравнение с сохранённой версией; `null` и пустая строка эквивалентны), новая
> версия не создаётся и возвращается `422` (`BusinessRuleException`).
> Входные данные проверяются `PerformerCreationModelValidator` /
> `PerformerUpdationModelValidator` (см. раздел «Валидация»);
> ошибки возвращаются как `422 Unprocessable Entity`.

#### ContractGpd (`api/contract-gpd`)
- `GET /api/contract-gpd/all` — получить список всех договоров ГПД (с пагинацией через `PageOptionsRequest`); если договоров нет — пустой список `200`
- `GET /api/contract-gpd/performer/{performerId:guid}` — получить список договоров ГПД
  исполнителя (с пагинацией через `PageOptionsRequest`); если у исполнителя нет
  договоров — пустой список `200`; существование исполнителя не проверяется

---

## Реальная структура БД (DbContracts)

База данных `DbContracts` на PostgreSQL (`postgresql-container`) содержит 5 основных таблиц:

### Таблицы

#### 1. **WorkUnits** (Единицы работ)
| Столбец | Тип | Описание |
|---------|-----|----------|
| `Id` | `smallint` | Первичный ключ (PK) |
| `Name` | `varchar(50)` | Название единицы работы (макс. 50 символов) |

**Примеры данных:**
- `1` — машина
- `2` — шт.
- `3` — Кв.м.

#### 2. **WorkTypes** (Виды работ)
| Столбец | Тип | Описание |
|---------|-----|----------|
| `Id` | `uuid` | Первичный ключ (PK) |
| `Name` | `varchar(200)` | Название вида работы (макс. 200 символов) |
| `WorkUnitId` | `smallint` | Внешний ключ (FK) → ссылается на `WorkUnits.Id` |

#### 3. **Performers** (Исполнители договоров)
| Столбец | Тип | Описание |
|---------|-----|----------|
| `Id` | `uuid` | Первичный ключ (PK) |
| `EntityId` | `uuid` | Идентификатор истории |
| `CreateDate` | `timestamptz` | Дата создания (moment, UTC; default `now()`) |
| `EditDate` | `timestamptz` | Дата редактирования (nullable) |
| `Creator` | `varchar(255)` | Создатель |
| `Editor` | `varchar(255)` | Редактор (nullable) |
| `Snils` | `char(11)` | СНИЛС |
| `Inn` | `char(12)` | ИНН (nullable) |
| `Surname` | `varchar(250)` | Фамилия |
| `Name` | `varchar(250)` | Имя |
| `Patronymic` | `varchar(250)` | Отчество |
| `Gender` | `integer` | Пол |
| `PassportSeries` | `char(4)` | Серия паспорта |
| `PassportNumber` | `char(6)` | Номер паспорта |
| `PassportIssuePlace` | `varchar(500)` | Место выдачи паспорта |
| `PassportIssueDate` | `date` | Дата выдачи паспорта (календарная дата) |
| `PassportDepartmentCode` | `char(6)` | Код подразделения |
| `PassportBirthPlace` | `varchar(500)` | Место рождения |
| `PassportBirthDate` | `date` | Дата рождения (календарная дата) |
| `PassportRegistrationPlace` | `varchar(500)` | Место регистрации |

> **Синхронизация с MS SQL:** схема `DbContracts.dbo.Performers` в MS SQL
> актуализирована до того же состояния: `PassportBirthDate`/`PassportIssueDate` —
> `date`, `CreateDate`/`EditDate` — `datetimeoffset(7)` (существующие значения
> трактовались как московское время `+03:00` при миграции), `CreateDate` имеет
> default `SYSDATETIMEOFFSET()`. EF Core маппит `DateTimeOffset` ↔ `datetimeoffset`
> (MS SQL) и `DateTimeOffset` ↔ `timestamptz` (PostgreSQL), `DateOnly` ↔ `date` —
> в обоих провайдерах.

#### 4. **ContractGpds** (Договоры ГПД)
| Столбец | Тип | Описание |
|---------|-----|----------|
| `Id` | `uuid` | Первичный ключ (PK) |
| `Number` | `varchar(100)` | Номер договора |
| `SigningDate` | `date` | Дата подписания (календарная дата) |
| `HoldingDate` | `date` | Дата принятия (nullable) |
| `ProxyDate` | `date` | Дата доверенности |
| `PaymentSum` | `numeric` | Сумма платежа |
| `PerformerId` | `uuid` | Внешний ключ (FK) → `Performers.Id`, `ON DELETE CASCADE` |
| `ShopId` | `integer` | ИД магазина |
| `ShopName` | `varchar(250)` | Название магазина (nullable) |
| `ShopAddress` | `varchar(300)` | Адрес магазина |
| `Confidant` | `varchar(100)` | Доверенное лицо (nullable) |
| `CompanyId` | `integer` | ИД компании |
| `CompanyName` | `varchar(250)` | Название компании |
| `CompanyAddress` | `varchar(250)` | Адрес компании |
| `CompanyInnAndKpp` | `varchar(22)` | ИНН и КПП компании (nullable) |
| `CompanyAccountNumber` | `char(20)` | Номер счёта компании (nullable) |
| `CompanyAccountBank` | `varchar(100)` | Банк компании (nullable) |
| `CompanyCorrespondentAccountNumber` | `char(20)` | Корр. счёт компании (nullable) |
| `CompanyBik` | `char(9)` | БИК компании (nullable) |
| `CompanyOgrn` | `varchar(13)` | ОГРН компании (nullable) |
| `ContractGpdId` | `uuid` | Self-FK → `ContractGpds.Id` (связанный договор, nullable) |
| `StartDate` | `date` | Дата начала договора |
| `EndDate` | `date` | Дата окончания договора |
| `PaymentDate` | `date` | Дата платежа (nullable) |
| `Place` | `varchar(100)` | Место договора |
| `OriginalReceived` | `boolean` | Признак получения оригинала |

#### 5. **ContractGpdWorks** (Работы договоров ГПД)
| Столбец | Тип | Описание |
|---------|-----|----------|
| `Id` | `uuid` | Первичный ключ (PK) |
| `Count` | `smallint` | Количество |
| `ContractGpdId` | `uuid` | Внешний ключ (FK) → `ContractGpds.Id` |
| `WorkTypeId` | `uuid` | Внешний ключ (FK) → `WorkTypes.Id` |

> Таблица `ContractGpdWorks` в приложении пока не используется (сущность не заведена);
> перечислена для полноты схемы.

### Схема связей
```
WorkUnits (1) ────< (M) WorkTypes
Performers (1) ────< (M) ContractGpds
ContractGpds (1) ────< (M) ContractGpdWorks >──── (1) WorkTypes
ContractGpds (1) ────< (M) ContractGpds  (self-FK ContractGpdId)
```
- **WorkUnits → WorkTypes:** один ко многим (1:M), ограничение `FK_WorkTypes_WorkUnits`. Одна единица работы (`WorkUnit`) может использоваться в **многих** видах работ (`WorkType`). Поле `WorkUnitId` может быть NULL.
- **Performers → ContractGpds:** один ко многим (1:M), ограничение `FK_ContractGpds_Performers`, `ON DELETE CASCADE`. У одного исполнителя может быть **много** договоров ГПД (в данных до 115 на исполнителя) — поэтому выборка реализована с пагинацией.
- **ContractGpds → ContractGpdWorks:** один ко многим (1:M), ограничение `FK_ContractGpdWorks_ContractGpds`; `ContractGpdWorks.WorkTypeId` ссылается на `WorkTypes.Id` (`FK_ContractGpdWorks_WorkTypes`).
- **ContractGpds → ContractGpds (self-FK):** ограничение `FK_ContractGpds_ContractGpds`, поле `ContractGpdId` может быть NULL.

### Индексы
- `PK_WorkUnits` (btree, Id)
- `PK_WorkTypes` (btree, Id)
- `PK_Performers` (btree, Id)
- `PK_ContractGpds` (btree, Id)
- `PK_ContractGpdWorks` (btree, Id)
- `IX_Performers_EntityId` (btree, EntityId) — ускоренный поиск версий исполнителя по истории (`EntityId`); создан через SQL в PostgreSQL и MS SQL

---

## TODO / Известные места

- В `ContractGpdDbContext.OnConfiguring()` стоит `Debug.WriteLine` для логирования SQL-запросов (комментарий: *"для отладки, потом заменить на нормальное протоколирование"*)
- Строки подключения и чувствительные данные хранятся в User Secrets для dev-окружения
