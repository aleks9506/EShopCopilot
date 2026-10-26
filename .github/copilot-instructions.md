# EShop Copilot Instructions

## Build and run

- The solution targets .NET 10 and uses Aspire 13. Build it from the repository root with:

  ```powershell
  dotnet build src\EShop.sln
  ```

- Start the distributed application with the Aspire CLI from `src`:

  ```powershell
  cd src
  aspire run
  ```

- Alternatively, start the Aspire host directly from the repository root:

  ```powershell
  dotnet run --project src\EShop.AppHost
  ```

- There are currently no test projects or repository-defined lint commands. `src\EShop.ApiService\EShop.ApiService.http` contains manual requests for the product API.

## Architecture

- `EShop.AppHost` orchestrates the distributed application. It starts `EShop.ApiService` as `apiservice`, starts `EShop.Web` as `webfrontend`, injects the API service reference into the web project, and waits for the API health check before the web project starts.
- `EShop.ApiService` is a .NET Minimal API. `Program.cs` owns dependency registration and application-wide middleware; each feature exposes a `Map...Endpoints` extension method from `Endpoints` and is mapped from `Program.cs`.
- The current product feature flows from `ProductEndpoints` (HTTP routing, typed results, request validation) to `ProductService` (state and CRUD operations) to the `Product` model. Data is intentionally in memory and is reset whenever the API restarts.
- `EShop.Web` is a Blazor Server application using interactive server components. It currently provides the starter UI and has no API client or product UI.
- Both runnable services reference `EShop.ServiceDefaults`. Call `AddServiceDefaults()` during startup and `MapDefaultEndpoints()` during endpoint mapping to preserve the shared service discovery, resilient HTTP client, OpenTelemetry, and development-only `/health` and `/alive` endpoints.

## API conventions

- Implement API features as endpoint extension classes in `EShop.ApiService\Endpoints`. Each extension maps a resource-specific `MapGroup("/api/<resource>")`; map the extension once from `Program.cs`.
- Keep `Program.cs` focused on application-wide middleware, service registration, and endpoint-extension mapping. Keep request validation and HTTP-result translation in endpoint handlers; keep state and CRUD logic in services.
- Retain `AddServiceDefaults()` before service registration and `MapDefaultEndpoints()` before feature endpoint mapping in every runnable service. Do not duplicate the health check, OpenTelemetry, service discovery, or resilient HTTP-client setup supplied by `EShop.ServiceDefaults`.

- Keep endpoint groups under `/api/<resource>` and add `.WithTags(...)` plus stable `.WithName(...)` metadata. Use `TypedResults` and a `Results<...>` union to declare each endpoint's possible HTTP responses.
- Validate write requests at the endpoint boundary and return `TypedResults.ValidationProblem(...)`; services return `null` or `false` for absent resources so endpoints can translate that into `404 Not Found`.
- `ProductService` is registered as a singleton so in-memory state persists for the application's lifetime. Any new mutable state in this service must remain protected by its `_lock`, including ID allocation and collection access.
- Use the `ApiService.http` file as the API request catalog when endpoints or request shapes change.

## .NET 10 style

- Target `net10.0` and use the repository's modern C# style: file-scoped namespaces, nullable reference types, implicit usings, target-typed `new()`, and collection expressions such as `[]` and `[item]` where they improve clarity.
- Prefer Minimal API conventions already used here: route constraints such as `{id:int}`, route groups, endpoint extension methods, dependency injection through handler parameters, and typed HTTP results.
