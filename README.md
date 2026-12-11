# Employee Learning API

Minimal CQRS sample aligned with Experience Control (`AGENTS.md` in experience-control-backend): **IRequestBus** (no MediatR), **vertical slices**, **ports/adapters**, **FluentValidation** pipeline, **FusionCache** hybrid cache, **Swagger UI**, **`authtoken`** header, **Serilog**.

Use this README as a map from **HTTP** down to **SQLite/Redis** and back.

---

## Run

```bash
cd ~/Sample/employee-learning-api
make build
make db-init    # optional: SQLite schema only (also runs on startup)
make run
```

| What | URL |
|------|-----|
| API base | `http://localhost:5080` |
| Swagger | `http://localhost:5080/swagger` |
| Health (no token) | `GET /health` |

### Auth

API routes require header **`authtoken`** (`Auth:ExpectedToken` in `appsettings.json`, default `dev-learning-token`).

```bash
export AUTH_TOKEN=dev-learning-token
curl -s -H "authtoken: $AUTH_TOKEN" ...
```

### Docker

```bash
cd ~/Sample/employee-learning-api
docker compose up --build
```

### Try the API

```bash
TOKEN=dev-learning-token

curl -s -X POST http://localhost:5080/api/v1/employees \
  -H "Content-Type: application/json" \
  -H "authtoken: $TOKEN" \
  -d '{"Name":"Ada Lovelace","Email":"ada@example.com","Department":"Engineering"}'

curl -s -H "authtoken: $TOKEN" "http://localhost:5080/api/v1/employees?Offset=0&Size=25"
curl -s -H "authtoken: $TOKEN" "http://localhost:5080/api/v1/employees/{EMPLOYEE_ID}"
curl -s -o /dev/null -w "%{http_code}\n" -X DELETE \
  -H "authtoken: $TOKEN" "http://localhost:5080/api/v1/employees/{EMPLOYEE_ID}"
```

---

## Solution layout (projects)

| Project | Role |
|---------|------|
| **WebApi** | Host: `Program.cs`, middleware, Swagger, calls `MapEndpoints` |
| **Application** | Vertical slices, **handlers**, **validators**, **managers**, **ports** (interfaces) |
| **Domain** | Entities (`Employee`), DTOs (`Entities/Dto/EmployeeDto`), `HttpError`, responses |
| **Persistence** | **Adapters**: Dapper + SQLite (`EmployeeReader`, `EmployeeWriter`, SQL in `EmployeeQueries`) |
| **Infrastructure** | **Adapters**: module cache (`EmployeeCache` → shared `ICache`) |
| **Shared.Contracts** | `IRequestBus`, `IRequestHandler`, `IRequestPipeline`, HTTP request markers |
| **Shared.Infrastructure** | `RequestBus`, pipelines, `MapEndpoints`, FusionCache adapter, Serilog, auth middleware |

Dependency rule (same as Experience Control): **WebApi → Application → Persistence/Infrastructure → Domain**. Application defines **ports**; Persistence/Infrastructure **implement** them. Projects do not reference each other across “service” boundaries in the big EC repo; here it is one API with the same pattern.

```mermaid
flowchart TB
  subgraph host [WebApi]
    Program[Program.cs]
    MW[Middleware]
    Map[MapEndpoints]
  end

  subgraph app [Application]
    Slice[Vertical slices]
    Mgr[IEmployeeManager]
    Ports[Ports: IReader IWriter ICache]
  end

  subgraph adapters [Adapters]
    Pers[Persistence: EmployeeReader/Writer]
    Infra[Infrastructure: EmployeeCache]
    Fusion[FusionCacheAdapter + ICache]
  end

  subgraph domain [Domain]
    Ent[Employee]
    Dto[EmployeeDto]
  end

  Program --> Slice
  Map --> Bus[IRequestBus]
  Bus --> Slice
  Slice --> Mgr
  Mgr --> Ports
  Pers -.implements.-> Ports
  Infra -.implements.-> Ports
  Infra --> Fusion
  Pers --> SQLite[(SQLite)]
  Fusion --> Mem[Memory / optional Redis]
  Slice --> Dto
  Mgr --> Ent
```

---

## Vertical slices (one folder per operation)

Each HTTP operation is a **folder** under `Application/Endpoints/{Resource}/{Operation}/`. Employee resource uses plural `Employees`.

```
Application/Endpoints/Employees/
├── Ports/                    # outbound port interfaces (Application owns the contract)
│   ├── IEmployeeReader.cs
│   ├── IEmployeeWriter.cs
│   └── IEmployeeCache.cs
├── IEmployeeManager.cs       # inbound “manager” port for employee use-cases
├── EmployeeManager.cs        # partial class — constructor only
├── EmployeeManager.CreateEmployee.cs
├── EmployeeManager.GetEmployee.cs
├── EmployeeManager.ListEmployees.cs
├── EmployeeManager.DeleteEmployee.cs
├── CreateEmployeeDetails.cs
├── CreateEmployee/
│   ├── CreateEmployeeCommand.cs      # HTTP + IRequest<TResponse>
│   ├── CreateEmployeeHandler.cs
│   ├── CreateEmployeeValidator.cs
│   └── CreateEmployeeResponse.cs
├── GetEmployee/
│   ├── GetEmployeeQuery.cs
│   ├── GetEmployeeHandler.cs
│   ├── GetEmployeeValidator.cs
│   └── GetEmployeeResponse.cs
├── ListEmployees/            # … Query, Handler, Validator, Response
└── DeleteEmployee/           # … Command, Handler, Validator (204 via EmptyResponse)
```

**CQRS naming in this sample**

| HTTP | Slice type | Name pattern | Example |
|------|------------|--------------|---------|
| POST | Write | `{Verb}{Entity}Command` | `CreateEmployeeCommand` |
| GET (one) | Read | `{Verb}{Entity}Query` | `GetEmployeeQuery` |
| GET (list) | Read | `List{Entities}Query` | `ListEmployeesQuery` |
| DELETE | Write | `Delete{Entity}Command` | `DeleteEmployeeCommand` |

Each **Command/Query** class doubles as the route contract: it implements `IHttpRequest<TResponse>` plus `IPostRequest` / `IGetRequest` / `IDeleteRequest`, and exposes `Route`, `ParameterSource`, and `PossibleResponseCodes`.

---

## Ports and adapters

| Kind | Where defined | Who implements | Example |
|------|---------------|----------------|---------|
| **Inbound** manager | `Application/Endpoints/.../IEmployeeManager.cs` | `EmployeeManager` (Application) | Orchestrates create/get/list/delete |
| **Outbound** reader/writer | `Application/.../Ports/` | `Persistence/Adapters/Outbound/Employees/` | `IEmployeeReader` → `EmployeeReader` |
| **Outbound** cache | `Application/.../Ports/IEmployeeCache.cs` | `Infrastructure/Adapters/Outbound/Cache/EmployeeCache.cs` | Wraps shared `ICache` |
| **Shared cache port** | `Shared.Contracts/Ports/Outbound/Cache/ICache.cs` | `Shared.Infrastructure/.../FusionCacheAdapter.cs` | Hybrid memory (+ optional Redis) |

Handlers talk to **managers** and map to **DTOs** (`Domain/Entities/Dto/`). Managers talk only to **ports**, never to Dapper or FusionCache types directly.

---

## End-to-end request flow

Example: **`POST /api/v1/employees`** with JSON body.

```mermaid
sequenceDiagram
  participant Client
  participant Auth as AuthTokenMiddleware
  participant Map as Minimal API MapPost
  participant Bus as RequestBus
  participant Entry as EntryPipeline
  participant Val as ValidationPipeline
  participant NoC as NoContentPipeline
  participant H as CreateEmployeeHandler
  participant M as EmployeeManager
  participant W as EmployeeWriter
  participant C as EmployeeCache
  participant DB as SQLite

  Client->>Auth: authtoken + body
  Auth->>Map: OK
  Map->>Bus: Send(CreateEmployeeCommand)
  Bus->>Entry: Invoke
  Entry->>Val: Invoke
  Val->>Val: FluentValidation CreateEmployeeValidator
  Val->>NoC: Invoke
  NoC->>H: Handle
  H->>M: CreateAsync(CreateEmployeeDetails)
  M->>W: InsertAsync(Employee)
  W->>DB: INSERT
  M->>C: SetAsync + InvalidateListAsync
  H-->>Bus: CreateEmployeeResponse + EmployeeDto
  NoC-->>Map: response
  Map-->>Client: 200/201 JSON
```

**Pipeline order** (important): `RequestBus` loads all `IRequestPipeline<TRequest,TResponse>` registrations and **reverses** them before chaining. Registration order in DI is Entry → NoContent → Validation, so execution order is **Entry → Validation → NoContent → Handler**.

| Pipeline | File | Purpose |
|----------|------|---------|
| Entry | `Shared.Infrastructure/Pipelines/EntryPipeline.cs` | Log method, path, request type |
| Validation | `Shared.Infrastructure/Pipelines/ValidationPipeline.cs` | Run all `IValidator<TRequest>`; `HttpError` 400 on failure |
| NoContent | `Shared.Infrastructure/Pipelines/NoContentPipeline.cs` | DELETE: turn `EmptyResponse` into **204** |

---

## How HTTP routes appear (no manual controller)

1. `WebApi/Program.cs` calls `app.MapEndpoints(typeof(CreateEmployeeCommand).Assembly)`.
2. `EndpointRegistrationExtensions.MapEndpoints` scans the Application assembly for classes that implement `IHttpRequest<T>` and `IGetRequest` / `IPostRequest` / `IDeleteRequest`.
3. For each type it reads `Route` (e.g. `/employees`) and passes it through `ApiRoutePrefix.Apply` → **`/api/v1/employees`**.
4. It wires `MapGet` / `MapPost` / `MapDelete` to `IRequestBus.Send<TRequest,TResponse>(request)`.

Path vs query: `ParameterSource` on the request type chooses `[AsParameters]` vs `QueryRequestBinder.Bind` for GET list.

---

## Startup: what gets registered where

Walk through `WebApi/Program.cs` top to bottom:

| Call | File | Registers |
|------|------|-----------|
| `Configure<AuthOptions>` | `Shared.Infrastructure/Configuration/Auth/AuthOptions.cs` | Auth header name, expected token |
| `AddRequestBusAndPipelines()` | `Shared.Infrastructure/DependencyInjection/PipelineServiceCollectionExtensions.cs` | `IRequestBus`, `EntryPipeline`, `NoContentPipeline`, `ValidationPipeline`, `IHttpContextAccessor` |
| `AddApplicationDependencies()` | `Application/DependencyInjection/ServiceCollectionExtensions.cs` | `IEmployeeManager` → `EmployeeManager`; **all** `IRequestHandler<,>` in Application assembly; **all** FluentValidation validators |
| `AddPersistence()` | `Persistence/DependencyInjection/ServiceCollectionExtensions.cs` | SQLite factory, `DatabaseInitializer`, `IEmployeeReader`/`IEmployeeWriter` → adapters |
| `AddInfrastructure()` | `Infrastructure/DependencyInjection/ServiceCollectionExtensions.cs` | `IEmployeeCache` → `EmployeeCache` |
| `AddHybridFusionCache()` | `Shared.Infrastructure/Configuration/Cache/CacheServiceCollectionExtensions.cs` | `ICache` → `FusionCacheAdapter`, FusionCache + optional Redis |
| `AddEmployeeLearningSwagger()` | `WebApi/Configuration/OpenApiExtensions.cs` | Swagger + `authtoken` security scheme |

**Middleware order** (after build): Swagger → `HttpErrorMiddleware` (maps `HttpError` to JSON) → `AuthTokenMiddleware` (requires `authtoken` except `/health`, `/swagger`) → Serilog request logging → endpoints.

**Database**: `DatabaseInitializer` runs on startup (and via `make db-init` / `--db-init`) to create the `Employees` table.

---

## File-by-file learning path (suggested order)

1. **`CreateEmployeeCommand.cs`** — route metadata + POST body shape.
2. **`CreateEmployeeValidator.cs`** — rules picked up by `AddValidatorsFromAssembly`.
3. **`CreateEmployeeHandler.cs`** — thin: map command → `CreateEmployeeDetails` → manager → DTO.
4. **`EmployeeManager.CreateEmployee.cs`** — business rules (duplicate email), calls ports.
5. **`Ports/IEmployeeWriter.cs`** + **`EmployeeWriter.cs`** — SQL via `EmployeeQueries`.
6. **`RequestBus.cs`** + **`ValidationPipeline.cs`** — how validation runs before the handler.
7. **`EndpointRegistrationExtensions.cs`** — how the command type becomes a live route.
8. **`Program.cs`** — glue everything together.

---

## Makefile

| Target | Action |
|--------|--------|
| `make build` | `dotnet build EmployeeLearning.slnx` |
| `make run` | Run WebApi |
| `make db-init` | `dotnet run -- --db-init` (schema only) |
| `make clean` | `dotnet clean` |

---

## DTOs

API shapes live in **`EmployeeLearning.Domain/Entities/Dto/`** (e.g. `EmployeeDto.FromEmployee`). Domain entity **`Employee`** stays persistence-friendly; handlers return response types that expose DTOs, not EF/Dapper types.# DotnetTemplate
