# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

ASP.NET Core Web API on .NET 10 (`net10.0`), solution file `webAPI.slnx`.

```powershell
dotnet build webAPI.slnx
# Run with the "home" environment (the only environment that has a connection string and enables Swagger)
$env:ASPNETCORE_ENVIRONMENT = "home"; dotnet run --project webAPI
```

- All launch profiles (`http`, `https`, `IIS Express`) set `ASPNETCORE_ENVIRONMENT=home`. Plain `dotnet run --project webAPI` uses the `http` profile (http://localhost:5083). `Development` has **no** connection string, so DB calls fail under it.
- Swagger UI (`/swagger`, backed by `/openapi/v1.json`) is mapped only when the environment is `home`.
- `webAPI/webAPI.http` holds sample requests.
- Tests: `dotnet test webAPI.slnx` runs the xUnit project `Tests/`. Services and controllers are unit-tested with Moq; repositories run against EF Core InMemory (`Tests/Helpers/TestDbContextFactory.cs`). Controller tests use the real AutoMapper profile (`Tests/Helpers/TestMapper.cs`). If the API is running, its bin folder is locked, so add `--artifacts-path <other folder>` to build somewhere else. No linter is configured.
- Integration tests (`Tests/Integration/`) start the whole API with `WebApplicationFactory<Program>` (environment `IntegrationTests`) and send real HTTP requests. They need SQL Server: by default `.\SQLEXPRESS`, database `MyStoreDB_IntegrationTests`, which is **dropped and recreated** on every run and emptied before every test. Override with the `INTEGRATION_TEST_CONNECTION_STRING` env var; the database name must contain `IntegrationTests` or the run refuses to start. Run only these with `dotnet test --filter "FullyQualifiedName~Integration"`.

### Database MCP server (Data API builder)

`dab-config.json` exposes the database through Data API builder, installed as a global tool (`dotnet tool install -g microsoft.dataapibuilder`). The connection string comes from `DAB_CONNECTION_STRING` in the git-ignored `.env` file.

```powershell
dab start      # REST /api, GraphQL /graphql, MCP /mcp on http://localhost:5000
```

`.mcp.json` registers it for Claude Code as `mystore-db`. All entities are `anonymous:read` only, and `User` excludes `Password`. To allow writes, change an entity's permissions (e.g. `dab update Product --permissions "anonymous:*"`).

## Architecture

Layered solution; each layer is its own project and references only the one below:

```
webAPI (controllers, Program.cs, wwwroot)  ->  Services (Service.csproj)  ->  Repository  ->  Entities (Entity.csproj)
                                                    \-> DTO
```

- **Entities** (`namespace Entity`): EF Core entity classes, database-first (scaffolded with EF Core Power Tools — see `Entities/efpt.config.json`). The DB is SQL Server `216775882_MyStoreDB`.
- **Repository** (`namespace Repository`): `MyStoreDBContext` (fluent-API mapping) plus one `IXRepository`/`XRepository` pair per aggregate. Repositories return entities and use `.Include(...)` where navigation data is needed by the DTO mapping (e.g. `Product.Category`, `Order.OrderItems.Product`).
- **Services** (`namespace Service`): business logic over repositories, still working in entities. `UserService` enforces password strength (score must be ≥ 3); failures are signalled by returning `null`, which controllers turn into `BadRequest`/`NoContent`.
- **DTO** (`namespace DTO`): positional `record` types, split into `...DTORequest` / `...DTOResponse` where input and output differ. (The project is an `Exe` with a placeholder `program.cs`.)
- **webAPI**: controllers under `api/[controller]` map DTO ⇄ entity with AutoMapper at the controller boundary, then call services. `wwwroot/` contains a small static HTML/JS front end (`home.html`, `Update.html`) that calls the API with `fetch`.

### Cross-cutting details

- **Code conventions**: REST and Clean Code rules for all new code are in `.claude/rules/rule.md`. Adding endpoints follows the `add-crud-endpoint` skill.
- **DI registration** is manual in `webAPI/Program.cs`: every new repository and service must be added there (`AddTransient<IX, X>()`).
- **AutoMapper profile** is `Services/Mapper.cs`. Because DTOs are positional records, properties that don't match by name must be mapped with `.ForCtorParam(...)` (e.g. `CategoryName` ⇄ `Category.CategoryName`, `ProductName` ⇄ `Product.ProductName`).
- **Connection strings** live in environment-specific files: `appsettings.home.json` (`ConnectionStrings:home`, local `.\SQLEXPRESS`) and `appsettings.school.json` (`ConnectionStrings:school`). `Program.cs` currently reads the `"home"` key.
- **Logging** is NLog (`builder.Host.UseNLog()`, with `NLog.MailKit`). `webAPI.csproj` links `nlog.config` from a path outside the repo, so it may be missing on other machines.
