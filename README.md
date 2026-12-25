# RM WebApi

ASP.NET Core Web API application (.NET 10) for managing **work types** (WorkType), **work units** (WorkUnit), **contract performers** (Performer) and **GPD contracts** (ContractGpd).

---

## Table of Contents

1. [General Architecture](#general-architecture)
2. [Layers and Project Purpose](#layers-and-project-purpose)
3. [Project Dependency Diagram](#project-dependency-diagram)
4. [UML Class Diagram of the Performer Domain](#uml-class-diagram-of-the-performer-domain)
5. [Database Model (ER Diagram)](#database-model-er-diagram)
6. [Database Selection](#database-selection)
7. [REST API Endpoints](#rest-api-endpoints)
8. [Build and Run](#build-and-run)
9. [Testing](#testing)

---

## General Architecture

The project follows a layered **Clean Architecture** style. Each layer only knows about the layer *below* it through its **abstractions** (interfaces). Concrete implementations are wired only at the composition point — the root project `RM.WebApi` (Composition Root).

```mermaid
flowchart TB
    Client["👤 Client<br/>(HTTP / Swagger)"]

    subgraph Presentation ["Presentation Layer"]
        WebApi["RM.WebApi<br/>(Controllers, Middleware, DI)"]
        Api["RM.Api<br/>(DTO + typed HttpClient)"]
    end

    subgraph Business ["Business Logic Layer"]
        BLL["RM.BLL<br/>(Services, Validators)"]
        BLLAbstractions["RM.BLL.Abstractions<br/>(service interfaces, models)"]
    end

    subgraph Data ["Data Access Layer"]
        DAL["RM.DAL<br/>(base repositories, DbContext)"]
        DALMsSql["RM.DAL.MsSql<br/>(EF Core: SqlServer)"]
        DALPostgreSql["RM.DAL.PostgreSql<br/>(EF Core: Npgsql)"]
        DALAbstractions["RM.DAL.Abstractions<br/>(entities, repository interfaces)"]
    end

    Common["RM.Common<br/>(constants, helpers)"]

    Client -->|HTTP| WebApi
    WebApi -->|uses| Api
    WebApi -->|calls via interfaces| BLLAbstractions
    BLL -.->|implements| BLLAbstractions
    BLL -->|uses via interfaces| DALAbstractions
    DAL -.->|implements| DALAbstractions
    DALMsSql -.->|inherits| DAL
    DALPostgreSql -.->|inherits| DAL
    WebApi -->|"Composition Root:<br/>chooses implementation"| DALMsSql
    WebApi -->|"Composition Root:<br/>chooses implementation"| DALPostgreSql
    Common --- WebApi
    Common --- BLL
    Common --- DAL
```

**Key principles:**

| Principle | How it is implemented |
|---|---|
| Dependency Inversion | BLL and DAL depend on abstractions, not implementations |
| Composition Root | All «interface → implementation» bindings live in `RM.WebApi/Extensions/` (`ServiceCollectionExtensions.cs`) |
| Contract isolation | Each layer has its own DTOs: `Entity` → `Model` → `Response` |
| Swappable database | MS SQL / PostgreSQL is selected via the `DataStorageType` configuration |

---

## Layers and Project Purpose

| Project | Layer | Purpose |
|---|---|---|
| `RM.WebApi` | Presentation | Controllers, Startup, DI registrations, Swagger, error-handling middleware (BLL exceptions → HTTP status codes: 400/404/409/422/500) |
| `RM.Api` | Presentation (client) | Request/Response DTOs, generated NSwag client |
| `RM.BLL` | Business Logic | Services (`WorkType`, `WorkUnit`, `Performer`, `ContractGpd`), FluentValidation validators, AutoMapper profiles |
| `RM.BLL.Abstractions` | Business Logic | Service interfaces, models (`PerformerModel`, `ContractGpdModel`, `PageOptionsModel`), validator interfaces |
| `RM.DAL` | Data Access | Base `ContractGpdDbContextBase`, base repository implementations |
| `RM.DAL.MsSql` | Data Access | Concrete EF Core DbContext for MS SQL Server |
| `RM.DAL.PostgreSql` | Data Access | Concrete EF Core DbContext for PostgreSQL |
| `RM.DAL.Abstractions` | Data Access | Entities (`WorkTypeEntity`, `WorkUnitEntity`, `PerformerEntity`, `ContractGpdEntity`), repository interfaces |
| `RM.Common` | Shared | Constants (`DatabaseConstants`, `ApiConstants`), helpers |
| `RM.BLL.Tests` | Tests | xUnit tests for BLL with mocks (Moq) |

---

## Project Dependency Diagram

Arrow direction means «depends on». All dependencies point strictly «downward», there are no cycles.

```mermaid
flowchart TD
    WebApi["RM.WebApi"]

    subgraph Abstractions ["Abstractions (contracts)"]
        BLLA["RM.BLL.Abstractions"]
        DALA["RM.DAL.Abstractions"]
    end

    subgraph Implementations ["Implementations"]
        BLL["RM.BLL"]
        DAL["RM.DAL"]
        DALMs["RM.DAL.MsSql"]
        DALPg["RM.DAL.PostgreSql"]
    end

    Api["RM.Api"]
    Common["RM.Common"]
    Tests["RM.BLL.Tests"]

    WebApi --> Api
    WebApi --> BLLA
    WebApi --> BLL
    WebApi --> DALA
    WebApi --> DAL
    WebApi --> DALMs
    WebApi --> DALPg
    WebApi --> Common

    BLL --> BLLA
    BLL --> DALA
    DAL --> DALA
    DALMs --> DAL
    DALPg --> DAL
    Tests --> BLLA
    Tests --> BLL
    Tests --> DALA

    style WebApi fill:#4472c4,color:#fff
    style Abstractions fill:#70ad47,color:#fff
    style Implementations fill:#ed7d31,color:#fff
```

---

## UML Class Diagram of the Performer Domain

End-to-end data path through the layers: `PerformerEntity` → `PerformerModel` → `PerformerResponse`. Each class lives in its own layer and does not depend on its neighbors directly — AutoMapper connects them. Creation goes in the opposite direction: `PerformerCreationRequest` → `PerformerCreationModel` → `PerformerEntity`, and the service returns the new performer's `Guid`. Update follows the same path: `PerformerUpdationRequest` → `PerformerUpdationModel` → `PerformerEntity`.

```mermaid
classDiagram
    direction TB

    class IPerformerRepository {
        <<interface>>
        <<RM.DAL.Abstractions>>
        +GetAllAsync(pageOptions)
        +GetByIdAsync(performerId)
        +CreateAsync(performer)
        +UpdateAsync(performer)
        +DeleteAsync(performerId, editor) int
    }
    class PerformerRepository {
        <<RM.DAL>>
        -dbContext : ContractGpdDbContextBase
        +GetAllAsync(pageOptions)
        +GetByIdAsync(performerId)
        +CreateAsync(performer)
        +UpdateAsync(performer)
        +DeleteAsync(performerId, editor) int
    }
    class PerformerEntity {
        <<RM.DAL.Abstractions>>
        +Guid Id
        +Guid EntityId
        +DateTimeOffset CreateDate
        +DateTimeOffset? EditDate
        +string Creator
        +string? Editor
        +string Snils
        +string? Inn
        +string Surname
        +string Name
        +string Patronymic
        +GenderEnum Gender
        +... passport data (8 fields)
    }

    class IPerformerService {
        <<interface>>
        <<RM.BLL.Abstractions>>
        +GetAllAsync(pageOptions)
        +GetByIdAsync(performerId)
        +CreateAsync(performerCreationModel) Guid
        +UpdateAsync(performerUpdationModel)
        +DeleteAsync(performerId, editor)
    }
    class PerformerService {
        <<RM.BLL>>
        -performerRepository : IPerformerRepository
        -pageOptionsValidator : IPageOptionsValidator
        +GetAllAsync(pageOptions)
        +GetByIdAsync(performerId)
        +CreateAsync(performerCreationModel) Guid
        +UpdateAsync(performerUpdationModel)
        +DeleteAsync(performerId, editor)
    }
    class PerformerModel {
        <<RM.BLL.Abstractions>>
        +Guid Id
        +GenderEnum Gender
        +string Surname
        +string Name
        +string Patronymic
        +... passport data
    }

    class PerformerApiController {
        <<RM.WebApi>>
        -performerService : IPerformerService
        -performerApiMappers : IPerformerApiMappers
        +GetAllAsync(pageOptions)
        +GetByIdAsync(performerId)
        +CreateAsync(performerCreationRequest) Guid
        +UpdateAsync(performerUpdationRequest)
        +DeleteAsync(performerId, editor)
    }
    class PerformerResponse {
        <<RM.Api>>
        +Guid Id
        +GenderEnum Gender
        +string Surname
        +string Name
        +string Patronymic
        +... passport data
    }

    class PerformerCreationRequest {
        <<RM.Api>>
        +string Creator
        +string Snils
        +string? Inn
        +string Surname
        +string Name
        +string Patronymic
        +GenderEnum Gender
        +... passport data
    }
    class PerformerCreationModel {
        <<RM.BLL.Abstractions>>
        +string Creator
        +string Snils
        +string? Inn
        +string Surname
        +string Name
        +string Patronymic
        +GenderEnum Gender
        +... passport data
    }
    class PerformerUpdationRequest {
        <<RM.Api>>
        +Guid Id
        +string Editor
        +string Snils
        +string? Inn
        +string Surname
        +string Name
        +string Patronymic
        +GenderEnum Gender
        +... passport data
    }
    class PerformerUpdationModel {
        <<RM.BLL.Abstractions>>
        +Guid Id
        +string Editor
        +string Snils
        +string? Inn
        +string Surname
        +string Name
        +string Patronymic
        +GenderEnum Gender
        +... passport data
    }

    IPerformerRepository <|.. PerformerRepository : implements
    IPerformerService <|.. PerformerService : implements
    PerformerRepository --> PerformerEntity : returns
    PerformerService --> IPerformerRepository : depends on
    PerformerService --> PerformerModel : returns
    PerformerApiController --> IPerformerService : depends on
    PerformerApiController --> PerformerResponse : returns
    PerformerApiController --> PerformerCreationRequest : accepts
    PerformerApiController --> PerformerUpdationRequest : accepts
    PerformerCreationRequest --> PerformerCreationModel : maps to
    PerformerCreationModel --> PerformerEntity : maps to
    PerformerUpdationRequest --> PerformerUpdationModel : maps to
    PerformerUpdationModel --> PerformerEntity : maps to

    style IPerformerRepository fill:#70ad47,color:#fff
    style IPerformerService fill:#70ad47,color:#fff
    style PerformerEntity fill:#ed7d31
    style PerformerModel fill:#ed7d31
    style PerformerResponse fill:#ed7d31
```

---

## Database Model (ER Diagram)

The `DbContracts` database (PostgreSQL / MS SQL):

```mermaid
erDiagram
    WORK_UNITS ||--o{ WORK_TYPES : "FK_WorkTypes_WorkUnits"
    PERFORMERS ||--o{ CONTRACT_GPDS : "FK_ContractGpds_Performers (ON DELETE CASCADE)"
    CONTRACT_GPDS ||--o{ CONTRACT_GPD_WORKS : "FK_ContractGpdWorks_ContractGpds"
    WORK_TYPES ||--o{ CONTRACT_GPD_WORKS : "FK_ContractGpdWorks_WorkTypes"
    CONTRACT_GPDS ||--o{ CONTRACT_GPDS : "FK_ContractGpds_ContractGpds (self)"
    PERFORMERS {
        uuid Id PK
        uuid EntityId
        timestamptz CreateDate
        timestamptz EditDate
        varchar Creator
        varchar Editor
        varchar Snils
        varchar Inn
        varchar Surname
        varchar Name
        varchar Patronymic
        int Gender
        varchar PassportNumber
        varchar PassportSeries
        varchar PassportIssuePlace
        date PassportIssueDate
        varchar PassportDepartmentCode
        varchar PassportBirthPlace
        date PassportBirthDate
        varchar PassportRegistrationPlace
    }
    WORK_UNITS {
        smallint Id PK
        varchar Name "max 50"
    }
    WORK_TYPES {
        uuid Id PK
        varchar Name "max 200"
        smallint WorkUnitId FK "nullable"
    }
    CONTRACT_GPDS {
        uuid Id PK
        varchar Number "max 100"
        date SigningDate
        date HoldingDate "nullable"
        date ProxyDate
        numeric PaymentSum
        uuid PerformerId FK
        int ShopId
        varchar ShopName "max 250, nullable"
        varchar ShopAddress "max 300"
        varchar Confidant "max 100, nullable"
        int CompanyId
        varchar CompanyName "max 250"
        varchar CompanyAddress "max 250"
        varchar CompanyInnAndKpp "max 22, nullable"
        char CompanyAccountNumber "20, nullable"
        varchar CompanyAccountBank "max 100, nullable"
        char CompanyCorrespondentAccountNumber "20, nullable"
        char CompanyBik "9, nullable"
        varchar CompanyOgrn "max 13, nullable"
        uuid ContractGpdId FK "self, nullable"
        date StartDate
        date EndDate
        date PaymentDate "nullable"
        varchar Place "max 100"
        bool OriginalReceived
    }
    CONTRACT_GPD_WORKS {
        uuid Id PK
        smallint Count
        uuid ContractGpdId FK
        uuid WorkTypeId FK
    }
```

**Relationships:**

- `WorkUnits` (1) ──< `WorkTypes` (M): one work unit is used by many work types; `WorkTypes.WorkUnitId` can be `NULL`.
- `Performers` (1) ──< `ContractGpds` (M): one performer can have many GPD contracts (up to 115 in the data), so the list endpoint is paginated; `ON DELETE CASCADE`.
- `ContractGpds` (1) ──< `ContractGpdWorks` (M) >── (1) `WorkTypes`: works of a GPD contract; `ContractGpdWorks` is not used by the application yet (no entity).
- `ContractGpds` ──< `ContractGpds` (self-FK `ContractGpdId`, nullable): a contract can reference a related contract.

---

## Database Selection

The storage backend is selected once at application startup from configuration:

```mermaid
flowchart LR
    Start["Startup.RegisterDbContexts"] --> Read{"DataStorageType<br/>from configuration"}
    Read -->|MSSQL| MsSql["ContractGpdDbContext<br/>(UseSqlServer)"]
    Read -->|PostgreSQL| Pg["ContractGpdDbContext<br/>(UseNpgsql)"]
    Read -->|other| Err["InvalidOperationException"]
    MsSql --> DI["AddDbContext<br/>(base → concrete context)"]
    Pg --> DI
```

The `DataStorageType` value (`"MSSQL"` / `"PostgreSQL"`) and connection strings are set in `appsettings*.json` / User Secrets.

---

## REST API Endpoints

All endpoints are implemented end-to-end through the layers (`Controller` → `BLL service` → `Repository`).

### WorkType — `api/work-type`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/work-type/all` | Get all work types (paginated) |
| `GET` | `/api/work-type/{workTypeId:guid}` | Get a work type by ID |
| `POST` | `/api/work-type` | Create a work type |
| `PUT` | `/api/work-type` | Update a work type |
| `DELETE` | `/api/work-type/{workTypeId:guid}` | Delete a work type |

### WorkUnit — `api/work-unit`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/work-unit` | Get all work units |
| `GET` | `/api/work-unit/{workUnitId:int}` | Get a work unit by ID |

> 💡 `workUnitId` is `int` (the `WorkUnits.Id` column is `smallint`/`short`). The parameter is `int` in the route because ASP.NET Core doesn't have a built-in `:short` constraint — model binding converts `int` → `short` automatically. Non-numeric IDs return 404, values outside the `short` range return 400, and a non-existent ID returns **204 No Content** (the action returns `null`).

### Performer — `api/performer`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/performer/all` | Get all contract performers (paginated) |
| `GET` | `/api/performer/{performerId:guid}` | Get a contract performer by ID |
| `POST` | `/api/performer` | Create a contract performer; returns the new performer's `Guid` |
| `PUT` | `/api/performer` | Update a contract performer (the performer's `Id` is part of the body); returns the `Guid` of the new performer version |
| `DELETE` | `/api/performer/{performerId:guid}?editor=...` | Logically delete a contract performer (sets `EditDate` and `Editor`; the row is kept for contract history) |

> 💡 The `POST` payload is validated by `PerformerCreationModelValidator`, and the `PUT` payload by `PerformerUpdationModelValidator` (required fields, SNILS/INN/passport lengths matching the `Performers` schema, `Gender` enum membership, dates not in the future). Invalid input returns **422 Unprocessable Entity** with a `ValidationProblemDetails` body listing per-field errors. A semantically no-op update (all fields equal to the stored version, `null` and empty string treated as equal) is rejected with **422 Unprocessable Entity** and error code `business_rule` (no new version is created).

> 💡 **Versioning (SCD Type 2):** performers are stored as a history of versions linked by `EntityId`. An update creates a new version (new `Id`, same `EntityId`) and marks the previous one as outdated (`EditDate` is set); only the current version (`EditDate` is `null`) is returned by `GET /api/performer/all`. Updating a performer by an outdated `Id` returns **409 Conflict**. `PUT` returns the `Guid` of the new version, so callers can link new contracts to the current version while old contracts keep referencing the outdated one. In the same transaction, not-yet-accepted contracts (`HoldingDate IS NULL`) of the old version are re-linked to the new version (`PerformerId = newVersion.Id`), while accepted contracts (`HoldingDate IS NOT NULL`) stay bound to the old version. `DELETE` is logical: it sets `EditDate`/`Editor` on the current version, so contracts referencing any version of the performer remain intact.

### ContractGpd — `api/contract-gpd`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/contract-gpd/all` | Get all GPD contracts (paginated via `PageOptionsRequest`) |
| `GET` | `/api/contract-gpd/performer/{performerId:guid}` | Get GPD contracts of a specific performer (paginated via `PageOptionsRequest`) |

> 💡 Only reading is supported so far (no CRUD). If there are no contracts (or the performer has none), an empty list **200** is returned; the performer's existence is not checked. Invalid paging options (`PageNumber` < 1, `PageSize` outside 1–1000) return **422 Unprocessable Entity**.

---

## Build and Run

```bash
# Build
cd RM
dotnet build RM.sln

# Run (Development, ports 5000/5001)
cd RM.WebApi
dotnet run

# Swagger (in Development)
# https://localhost:5001/swagger
```

### Configuration

| Setting | Description |
|---|---|
| `DataStorageType` | Storage type: `"MSSQL"` or `"PostgreSQL"` |
| `ConnectionStrings:MsSqlDbContractConnection` | MS SQL connection string |
| `ConnectionStrings:PostgreDbContractConnection` | PostgreSQL connection string |

---

## Testing

```bash
cd RM.BLL.Tests
dotnet test
```

BLL tests are isolated from the database: repositories are mocked with Moq, while AutoMapper profiles are used for real.