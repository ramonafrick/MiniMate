---
name: dotnet10
description: .NET 10 / C# conventions for MiniMate — nullable and implicit usings, primary constructors, collection expressions, async/CancellationToken, HttpClient via AddHttpClient, DI lifetimes, JSON models for external APIs (Open-Meteo), package versions, and dotnet CLI commands (build, format, test, publish). Use for general C# code in any MiniMate project, when adding packages/projects, or when fixing compiler errors.
---

# .NET 10 conventions — MiniMate

Related skills: `architecture` (where code goes), `blazor-ui` (components), `localization` (texts), `maui-android` (Android/APK), `release`.

## Project settings

`net10.0`, `<Nullable>enable</Nullable>`, `<ImplicitUsings>enable</ImplicitUsings>`. Modules use the Razor SDK. Package versions are set per csproj (no central package management yet); keep Microsoft.* packages on the same 10.0.x version across projects.

## Code style

- Primary constructors for injected services; collection expressions (`[]`); file-scoped or existing namespace style of the file you edit — match neighbouring files.
- No `.Result` / `.Wait()`; `async`/`await` end-to-end; pass `CancellationToken` into cancellable I/O.
- External API access only through a service behind an interface in `Application/Contracts`, registered with `services.AddHttpClient<IFoo, Foo>()`. Map API models (`Application/Models`) to `Domain` types at the service boundary.
- Handle API/network failures explicitly (kid-facing message from resources, not an exception text).
- No secrets in code or `wwwroot` — everything shipped to the browser/APK is public. Open-Meteo needs no key.
- Comments only for non-obvious *why*.

## Commands

```bash
dotnet build src/MiniMate.sln                      # needs MAUI workloads; see below if it fails
dotnet format src/MiniMate.sln --verify-no-changes
dotnet test src/MiniMate.sln                       # no test projects exist yet — if added, they go under tests/
dotnet run --project src/MiniMate.Web              # web host
dotnet publish src/MiniMate.Web -c Release         # web deployment
```

Building only the web + modules (no MAUI workload): `dotnet build src/MiniMate.Web`. MAUI/APK commands: see `maui-android`.

## Tests

No test projects exist yet. When adding the first: `tests/MiniMate.Modules.<X>.Tests` (xUnit; bUnit for components), hand-written fakes or NSubstitute (decide once, record it here), never real HTTP calls.
