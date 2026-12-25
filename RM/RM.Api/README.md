# 📦 RM.Api

> A client library for interacting with **RM Web API**. Provides typed HTTP clients for working with work types, work units, contract performers, and GPD contracts.

---

## 📋 Table of Contents

- [About](#about)
- [Install](#install)
- [How to Use](#how-to-use)
  - [Manual Setup](#example-for-regular-applications-manual-setup)
  - [ASP.NET Core (DI)](#example-for-web-applications-aspnet-core)
- [Target Framework & Compatibility](#target-framework--compatibility)
- [API Client Generation](#api-client-generation)
- [Main Types](#main-types)
- [Project Structure](#project-structure)
- [Version History](#version-history)

---

## 📖 About

[](#about)

The RM.Api package provides a comprehensive set of tools for interacting with the RM Web API. It offers a clean and modern API for handling work types, work units, contract performers, and GPD contracts through typed HTTP clients.

The package targets **.NET Standard 2.0**, so it is usable from **.NET Framework 4.6.1+** (including **4.8**), **.NET Core 2.0+** and **.NET 5+** applications.


---

## 🚀 Install

[](#install)

```bash
dotnet add package RM.Api
```

For a **.NET Framework 4.8** project (packages.config or `PackageReference`):

```powershell
Install-Package RM.Api
```

The package brings `Microsoft.Extensions.Http` and `System.Text.Json` as its only dependencies.

---

## 🚀 How to Use

[](#how-to-use)

### 📚 Using the API Service Classes

[](#using-the-api-service-classes)

The `WorkTypeService`, `WorkUnitService`, `PerformerService`, and `ContractGpdService` classes are used to interact with the RM Web API endpoints. They encapsulate:

| Feature | Description |
|---------|-------------|
| `HttpClient` | Correct creation and configuration of HTTP client |
| Serialization | Automatic serialization/deserialization of requests and responses |
| REST API | Communication with RM Web API REST endpoints |
| Mapping | Conversion between DTOs and generated API client models |

> ⚠️ **Important:** The services must be created via dependency injection or with a properly configured `IHttpClientFactory`.

> 💡 **Named client:** all services resolve a named `HttpClient` registered under the name `"RmWebApi"`. This name is a fixed part of the contract — the internal constant holding it is not exposed publicly, so use the literal string when configuring the client yourself.

> ⚠️ **Base address:** the library does **not** set `HttpClient.BaseAddress`. The generated client sends relative URIs (`api/work-type`, `api/performer/...`), so a base address must always be configured by the consumer — otherwise requests fail with `InvalidOperationException: ... BaseAddress must be set.`

---

### 🛠 Example for Regular Applications (Manual Setup)

[](#example-for-regular-applications-manual-setup)

```csharp
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using RM.Api.DTOs.Requests;
using RM.Api.Enums;
using RM.Api.Services;

// 1. Create service collection and register the named HttpClient used by the services.
var services = new ServiceCollection();

services.AddHttpClient("RmWebApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:7121/"); // required
    client.Timeout = TimeSpan.FromSeconds(30);
});

// 2. Register the services (AddRmWebApi covers WorkType, WorkUnit, Performer and ContractGpd).
services.AddScoped<IWorkTypeService, WorkTypeService>();
services.AddScoped<IWorkUnitService, WorkUnitService>();
services.AddScoped<IPerformerService, PerformerService>();
services.AddScoped<IContractGpdService, ContractGpdService>();

var serviceProvider = services.BuildServiceProvider();

// 3. Resolve services in a scope (they are Scoped).
using var scope = serviceProvider.CreateScope();
var workTypeService = scope.ServiceProvider.GetRequiredService<IWorkTypeService>();
var workUnitService = scope.ServiceProvider.GetRequiredService<IWorkUnitService>();
var performerService = scope.ServiceProvider.GetRequiredService<IPerformerService>();
var contractGpdService = scope.ServiceProvider.GetRequiredService<IContractGpdService>();

// 4. Execute operations
try
{
    // Get all work types
    var workTypes = await workTypeService.GetAllAsync(new PageOptionsRequest
    {
        PageNumber = 1,
        PageSize = 10
    });

    // Get all work units
    var workUnits = await workUnitService.GetAllAsync();

    // Get a single work unit by ID
    var workUnitId = (short)1;
    var workUnit = await workUnitService.GetByIdAsync(workUnitId);

    if (workUnit != null)
    {
        Console.WriteLine($"Work unit: {workUnit.Id} — {workUnit.Name}");
    }

    // Get all performers with pagination
    var performers = await performerService.GetAllAsync(new PageOptionsRequest
    {
        PageNumber = 1,
        PageSize = 10
    });

    // Get a single performer by ID
    var performerId = Guid.Parse("f47ac10b-58cc-4372-a567-0e02b2c3d479");
    var performer = await performerService.GetByIdAsync(performerId);

    if (performer != null)
    {
        Console.WriteLine($"Performer: {performer.Surname} {performer.Name} {performer.Patronymic}");
        Console.WriteLine($"SNILS: {performer.Snils}, INN: {performer.Inn}");
        Console.WriteLine($"Passport: {performer.PassportSeries} {performer.PassportNumber}");
    }

    // Logically delete a performer by ID (sets EditDate/Editor; the row is kept for history)
    await performerService.DeleteAsync(performerId, "admin");
    Console.WriteLine($"Deleted performer with ID: {performerId}");

    // Create a performer (returns the ID of the created performer)
    var createdPerformerId = await performerService.CreateAsync(new PerformerCreationRequest
    {
        Creator = "admin",
        Snils = "11223344595",
        Inn = "123456789012",
        Surname = "Ivanov",
        Name = "Ivan",
        Patronymic = "Ivanovich",
        Gender = GenderEnum.Male,
        PassportNumber = "123456",
        PassportSeries = "1234",
        PassportIssuePlace = "ОУФМС России",
        PassportIssueDate = new DateTime(2010, 5, 10),
        PassportDepartmentCode = "123456",
        PassportBirthPlace = "г. Москва",
        PassportBirthDate = new DateTime(1990, 3, 15),
        PassportRegistrationPlace = "г. Москва, ул. Ленина, д. 1"
    });

    Console.WriteLine($"Created performer with ID: {createdPerformerId}");

    // Update a performer (the performer's ID is part of the request body).
    // The update creates a new version of the performer (new Id, same EntityId),
    // so the method returns the Id of the new version.
    var updatedPerformerId = await performerService.UpdateAsync(new PerformerUpdationRequest
    {
        Id = createdPerformerId,
        Editor = "admin",
        Snils = "11223344595",
        Inn = "123456789012",
        Surname = "Ivanov",
        Name = "Ivan",
        Patronymic = "Ivanovich",
        Gender = GenderEnum.Male,
        PassportNumber = "123456",
        PassportSeries = "1234",
        PassportIssuePlace = "ОУФМС России",
        PassportIssueDate = new DateTime(2010, 5, 10),
        PassportDepartmentCode = "123456",
        PassportBirthPlace = "г. Москва",
        PassportBirthDate = new DateTime(1990, 3, 15),
        PassportRegistrationPlace = "г. Москва, ул. Ленина, д. 1"
    });

    Console.WriteLine($"Updated performer with new version ID: {updatedPerformerId}");

    // Create work type
    var workTypeId = await workTypeService.CreateAsync(new WorkTypeCreationRequest
    {
        Name = "Development",
        WorkUnitId = 1
    });

    Console.WriteLine($"Created work type with ID: {workTypeId}");

    // Get all GPD contracts with pagination
    var allContracts = await contractGpdService.GetAllAsync(new PageOptionsRequest
    {
        PageNumber = 1,
        PageSize = 10
    });

    foreach (var contract in allContracts)
    {
        Console.WriteLine($"Contract: {contract.Number}, performer: {contract.PerformerId}, signed: {contract.SigningDate:d}, sum: {contract.PaymentSum}");
    }

    // Get GPD contracts of a specific performer with pagination
    var contracts = await contractGpdService.GetByPerformerIdAsync(performerId, new PageOptionsRequest
    {
        PageNumber = 1,
        PageSize = 10
    });

    foreach (var contract in contracts)
    {
        Console.WriteLine($"Contract: {contract.Number}, signed: {contract.SigningDate:d}, sum: {contract.PaymentSum}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"API call failed: {ex.Message}");
}
```

> 💡 `PassportBirthDate` and `PassportIssueDate` are calendar dates: the time part is ignored on the server (stored as SQL `date`). The DTO properties remain `DateTime` for .NET Standard 2.0 compatibility — pass the date at midnight and read only the date part.

> 💡 On **.NET Framework** the same code works as shown; `IHttpClientFactory` is provided by the `Microsoft.Extensions.Http` dependency.

---

### 🔌 Example for Web Applications (ASP.NET Core)

[](#example-for-web-applications-aspnet-core)

`AddRmWebApi` registers the named `HttpClient` and all four services: `IWorkTypeService`, `IWorkUnitService`, `IPerformerService` and `IContractGpdService`. Only the base address must be configured explicitly:

```csharp
var builder = WebApplication.CreateBuilder(args);

// Registers HttpClient "RmWebApi" + IWorkTypeService + IWorkUnitService + IPerformerService + IContractGpdService (Scoped by default).
builder.Services.AddRmWebApi();

// Base address is not set by the library — configure the named client.
builder.Services.AddHttpClient("RmWebApi")
    .ConfigureHttpClient(client => client.BaseAddress = new Uri("https://localhost:7121/"));
```

Service lifetime can be changed:

```csharp
// Transient
builder.Services.AddRmWebApi(ServiceLifetime.Transient);

// Singleton
builder.Services.AddRmWebApi(ServiceLifetime.Singleton);
```

---

## 🎯 Target Framework & Compatibility

[](#target-framework--compatibility)

The assembly is built for **.NET Standard 2.0** (`lib/netstandard2.0/RM.Api.dll`), which makes it consumable from a wide range of runtimes:

| Consumer | Supported | Notes |
|----------|-----------|-------|
| .NET Framework 4.6.1+ (incl. 4.8) | ✅ | Primary target for legacy desktop clients |
| .NET Core 2.0+ | ✅ | |
| .NET 5 / 6 / 7 / 8 / 9 / 10 | ✅ | |
| Xamarin / Unity (netstandard2.0) | ✅ | Depends on runtime profile |

Dependency versions required by the package:

| Dependency | Version |
|------------|---------|
| `Microsoft.Extensions.Http` | 11.0.1 |
| `System.Text.Json` | 11.0.1 |

> 💡 `System.Text.Json` is referenced explicitly because .NET Standard 2.0 does not include it in the platform — it is required by the generated client for serialization.

---

## 🔄 API Client Generation

[](#api-client-generation)

The typed client `GeneratedApiClients/RmWebApiClient.cs` is **committed to the repository** and is part of the build — no code generation is required to compile or use the library. You only need to regenerate it when the OpenAPI specification changes (new/renamed endpoints, DTOs or enums).

### When to regenerate

1. Add or change a controller/DTO/enum in `RM.WebApi`.
2. Start the API and save the updated spec:
   `/swagger/v1/swagger.json` → `RM.Api/OpenApiSpecs/RmWebApi.v1.json`
3. Run the generation script and commit the new `RmWebApiClient.cs`.

### Running the script

```bash
cd RM/RM.Api/Scripts
./generate-client.sh
```

The script is self-contained and performs these steps:

1. 📌 Detects the installed .NET major version and selects the matching NSwag runtime (`Net80` / `Net90` / `Net100`).
2. 📦 Restores .NET tools from the local manifest `.config/dotnet-tools.json` (pinned `NSwag.ConsoleCore`).
3. 🏗 Generates the client from `OpenApiSpecs/RmWebApi.v1.json` via `dotnet tool run nswag run nswag.json`.
4. 📄 Writes the output to `GeneratedApiClients/RmWebApiClient.cs`.
5. 🧹 Restores `nswag.json` to its committed state.

### Prerequisites

- **.NET SDK 8, 9 or 10** — any one is enough; the script picks the runtime automatically.
- **NuGet access** — `dotnet tool restore` downloads `NSwag.ConsoleCore` on first run.

No global NSwag installation is needed: the tool is restored locally per the manifest, so the script behaves identically on developer machines and CI agents.

### Version pinning

The NSwag version is fixed in `RM/RM.Api/.config/dotnet-tools.json`:

```json
{
  "version": 1,
  "isRoot": true,
  "tools": {
    "nswag.consolecore": {
      "version": "14.8.0",
      "commands": ["nswag"]
    }
  }
}
```

> ⚠️ **Why the runtime is not pinned in `nswag.json`:** NSwag refuses to run a config whose `runtime` differs from the process runtime (e.g. `Net90` config under a `net10.0` toolchain), and the `/runtime:` command-line override is not accepted by `nswag run`. The script therefore injects the correct `runtime` value temporarily and removes it afterwards, keeping `nswag.json` runtime-agnostic in version control.

### Enum member names (`x-enumNames`)

By default Swashbuckle 10 serializes enums as raw numbers, which makes NSwag emit members named `_0`, `_1`. The document filter `RM.WebApi/Filters/EnumNamesDocumentFilter.cs` adds `x-enumNames` to the spec, so the generated client keeps readable names (e.g. `GenderEnum.Male` / `GenderEnum.Female`). See the project `AGENTS.md` for the full explanation and its limitations.

---

## 📦 Main Types

[](#main-types)

The main types provided by this library are:

### 🔧 Services

| Type | Description |
|------|-------------|
| `RM.Api.Services.IWorkTypeService` | Interface for work type operations |
| `RM.Api.Services.WorkTypeService` | Implementation for work types |
| `RM.Api.Services.IWorkUnitService` | Interface for work unit operations |
| `RM.Api.Services.WorkUnitService` | Implementation for work units |
| `RM.Api.Services.IPerformerService` | Interface for performer operations |
| `RM.Api.Services.PerformerService` | Implementation for performers |
| `RM.Api.Services.IContractGpdService` | Interface for GPD contract operations |
| `RM.Api.Services.ContractGpdService` | Implementation for GPD contracts |

#### 📋 Service Methods

<table>
  <thead>
    <tr>
      <th>Service</th>
      <th>Method</th>
      <th>Description</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td rowspan="5"><code>WorkTypeService</code></td>
      <td><code>GetAllAsync</code></td>
      <td>Gets all work types with pagination</td>
    </tr>
    <tr>
      <td><code>GetByIdAsync</code></td>
      <td>Gets a work type by ID</td>
    </tr>
    <tr>
      <td><code>CreateAsync</code></td>
      <td>Creates a work type</td>
    </tr>
    <tr>
      <td><code>DeleteAsync</code></td>
      <td>Deletes a work type by ID</td>
    </tr>
    <tr>
      <td><code>UpdateAsync</code></td>
      <td>Updates a work type</td>
    </tr>
    <tr>
      <td rowspan="2"><code>WorkUnitService</code></td>
      <td><code>GetAllAsync</code></td>
      <td>Gets all work units</td>
    </tr>
    <tr>
      <td><code>GetByIdAsync</code></td>
      <td>Gets a work unit by ID</td>
    </tr>
    <tr>
      <td rowspan="5"><code>PerformerService</code></td>
      <td><code>GetAllAsync</code></td>
      <td>Gets all contract performers with pagination</td>
    </tr>
    <tr>
      <td><code>GetByIdAsync</code></td>
      <td>Gets a contract performer by ID</td>
    </tr>
    <tr>
      <td><code>CreateAsync</code></td>
      <td>Creates a contract performer; returns the ID (<code>Guid</code>) of the created performer</td>
    </tr>
    <tr>
      <td><code>UpdateAsync</code></td>
      <td>Updates a contract performer (the performer's ID is part of the request); returns the ID (<code>Guid</code>) of the new performer version</td>
    </tr>
    <tr>
      <td><code>DeleteAsync</code></td>
      <td>Logically deletes a contract performer by ID (sets <code>EditDate</code>/<code>Editor</code>; the row is kept for contract history)</td>
    </tr>
    <tr>
      <td rowspan="2"><code>ContractGpdService</code></td>
      <td><code>GetAllAsync</code></td>
      <td>Gets all GPD contracts with pagination</td>
    </tr>
    <tr>
      <td><code>GetByPerformerIdAsync</code></td>
      <td>Gets GPD contracts of a specific performer with pagination</td>
    </tr>
  </tbody>
</table>

> 💡 **Note:** All methods accept an optional `CancellationToken?` parameter. For detailed signatures and XML documentation, see the corresponding interfaces (`IWorkTypeService`, `IWorkUnitService`, `IPerformerService`, `IContractGpdService`) in your IDE.

> ⚠️ **DI registration:** `AddRmWebApi()` registers `IWorkTypeService`, `IWorkUnitService`, `IPerformerService` and `IContractGpdService`. It does **not** set the `HttpClient` base address — see [ASP.NET Core example](#example-for-web-applications-aspnet-core).

### 📥 Requests

| Type | Description |
|------|-------------|
| `RM.Api.DTOs.Requests.WorkTypeCreationRequest` | DTO for creating a work type |
| `RM.Api.DTOs.Requests.WorkTypeUpdationRequest` | DTO for updating a work type |
| `RM.Api.DTOs.Requests.PerformerCreationRequest` | DTO for creating a contract performer |
| `RM.Api.DTOs.Requests.PerformerUpdationRequest` | DTO for updating a contract performer |
| `RM.Api.DTOs.Requests.PageOptionsRequest` | DTO for pagination options |

### 📤 Responses

| Type | Description |
|------|-------------|
| `RM.Api.DTOs.Responses.WorkTypeResponse` | Work type response DTO |
| `RM.Api.DTOs.Responses.WorkUnitResponse` | Work unit response DTO |
| `RM.Api.DTOs.Responses.PerformerResponse` | Performer response DTO |
| `RM.Api.DTOs.Responses.ContractGpdResponse` | GPD contract response DTO |

### 🎚 Enums

| Type | Description |
|------|-------------|
| `RM.Api.Enums.GenderEnum` | Gender of a contract performer (`Male`, `Female`) |

### 🔒 Internal Types

The following types are part of the assembly but **not** of its public API — they are implementation details and must not be referenced from consumer code:

| Type | Role |
|------|------|
| `RM.Api.GeneratedApiClients.RmWebApiClient` | NSwag-generated HTTP client wrapped by the services |
| `RM.Api.GeneratedApiClients.*` | Generated request/response models |
| `RM.Api.Mapping.Extensions.WorkTypeMapper`, `WorkUnitMapper`, `PerformerMapper`, `ContractGpdMapper` | Converters between generated models and DTOs |
| `RM.Api.Constants.ApiClientConstants` | Named client `"RmWebApi"` and default timeout |

> 💡 Because the generated models are internal, the public surface stays limited to service interfaces and DTOs, and the client can be regenerated or replaced without breaking consumers.

---

---

## 📁 Project Structure

[](#project-structure)

```
RM.Api/
├── .config/
│   └── dotnet-tools.json   # Pinned NSwag.ConsoleCore version for the script
├── Constants/              # Internal client constants (named client, timeout)
├── DTOs/
│   ├── Requests/           # Request DTOs
│   └── Responses/          # Response DTOs
├── Enums/                  # Public enums (GenderEnum)
├── Extensions/             # IServiceCollection extensions (AddRmWebApi)
├── GeneratedApiClients/    # NSwag generated clients (committed to the repo)
├── Mapping/
│   └── Extensions/         # Internal mappers between generated models and DTOs
├── Polyfills/              # Compiler attribute polyfills for .NET Standard 2.0
├── Services/               # API service implementations
├── Scripts/                # Client generation scripts
├── OpenApiSpecs/           # OpenAPI specifications
└── nswag.json              # NSwag generation settings
```

---

## 🕓 Version History

[](#version-history)

| Version | Target framework | Notes |
|---------|------------------|-------|
| **2.8.0** | `netstandard2.0` | **Breaking change:** `IPerformerService.UpdateAsync` now returns `Task<Guid>` instead of `Task` — the ID of the new performer version created by the update (`PUT /api/performer`). Since updates use SCD Type 2 versioning (a new version gets a new `Id`), callers need the new ID to link new contracts to the current version. |
| **2.7.0** | `netstandard2.0` | **Breaking change:** `IPerformerService.DeleteAsync` now takes a required `editor` parameter (`DeleteAsync(Guid, string, CancellationToken?)`) — the user who performed the logical delete (`DELETE /api/performer/{performerId}?editor=...`). Server-side deletion is now logical (sets `EditDate`/`Editor`), and performer updates use SCD Type 2 versioning (updating an outdated version returns **409 Conflict**). |
| **2.6.0** | `netstandard2.0` | Added `IContractGpdService.GetAllAsync(PageOptionsRequest, CancellationToken?)` — gets all GPD contracts with pagination (`GET /api/contract-gpd/all`). No breaking changes. |
| **2.5.0** | `netstandard2.0` | Added `IContractGpdService.GetByPerformerIdAsync(Guid, PageOptionsRequest, CancellationToken?)` — gets GPD contracts of a specific performer with pagination (`GET /api/contract-gpd/performer/{performerId}`). Added `ContractGpdResponse` DTO. `AddRmWebApi()` now also registers `IContractGpdService`. No breaking changes. |
| **2.4.0** | `netstandard2.0` | Added `IPerformerService.UpdateAsync(PerformerUpdationRequest, CancellationToken?)` — updates a contract performer (`PUT /api/performer`, the performer's ID is part of the request body). Added `PerformerUpdationRequest` DTO. No breaking changes. |
| **2.3.1** | `netstandard2.0` | Fixed `PerformerResponse.PassportBirthDate`/`PassportIssueDate` mapping: calendar dates (no time part) are now taken as-is instead of `.UtcDateTime`, which shifted the date one day back for clients in time zones ahead of UTC. Updated `System.Text.Json` to 11.0.1 and `Microsoft.Extensions.Http` to 11.0.1 (fixes known vulnerabilities in 11.0.0). Public API unchanged. |
| **2.3.0** | `netstandard2.0` | Added `IPerformerService.CreateAsync(PerformerCreationRequest, CancellationToken?)` — creates a contract performer (`POST /api/performer`) and returns its `Guid`. `AddRmWebApi()` now also registers `IPerformerService`. No breaking changes. |
| **2.2.0** | `netstandard2.0` | Updated dependencies to `Microsoft.Extensions.Http` 11.0.0 and `System.Text.Json` 11.0.0 (from 9.0.23). Target framework and public API (service interfaces, DTOs, `AddRmWebApi`) are unchanged. Consumers on .NET Framework may need binding redirects for the new dependency versions. |
| **2.1.0** | `netstandard2.0` | Added `IWorkUnitService.GetByIdAsync(short, CancellationToken?)` — get a work unit by ID (`GET /api/work-unit/{workUnitId}`). |
| **2.0.1** | `netstandard2.0` | Packaging fixes; public API unchanged. |
| **2.0.0** | `netstandard2.0` | Retargeted from `net9.0` to .NET Standard 2.0 — usable from **.NET Framework 4.6.1+** (incl. 4.8). Added explicit `System.Text.Json` dependency (required by the generated client on .NET Standard). Public API (service interfaces, DTOs, `AddRmWebApi`) is unchanged. |
| 1.0.0 | `net9.0` | First packaged release. |

> 💡 `PerformerService.CreateAsync` and `UpdateAsync` throw `ApiException` on a failed request; server-side validation errors and business-rule rejections (e.g. a `PUT` with unchanged performer data) surface as **HTTP 422** (the generated client does not deserialize the `ProblemDetails`/`ValidationProblemDetails` body into a typed exception). An outdated performer version returns **409 Conflict**.

---

## 💬 Feedback & Contributing

[](#feedback--contributing)

RM.Api is released as open source under the [MIT license](https://opensource.org/licenses/MIT). Bug reports, feature requests, and contributions are welcome.

---

*Generated for **RM Web API** • .NET Standard 2.0*
