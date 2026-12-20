---
name: testing
description: MiniMate test strategy — xUnit unit tests, bUnit component tests and Playwright E2E tests under tests/, project layout and naming, NSubstitute and stubbed HttpMessageHandler, fake localizer, culture pitfalls, E2E fixture with stubbed Open-Meteo/Nominatim, test commands and the E2E trait filter. Use when writing, running or planning tests, adding a test project, or deciding what to test at which level.
---

# Testing — xUnit, bUnit, Playwright

Related skills: `architecture` (what belongs where), `dotnet10` (commands), `localization`, `browser-check` (visual check ≠ E2E), `release` (CI).

## Layout

```
tests/
  MiniMate.<Module>.Tests/   one per module with logic: Location, Weather, Clothing, Profile
  MiniMate.E2E.Tests/        Playwright, runs against the Web host
```

- One test project per module; xUnit **and** bUnit tests live together in it. Mirror the module folders (`Application/…`, `Domain/…`, `UI/…`); namespace `MiniMate.<Module>.Tests`.
- Tests reference the module project, never the other way round, never a host. Modules without logic yet (Home, Calendar) get a test project when they get logic.
- Packages (set per csproj, `<Using Include="Xunit" />`): `xunit` 2.9, `Microsoft.NET.Test.Sdk`, `NSubstitute`, `bunit` 1.x. E2E: `Microsoft.Playwright` + own fixture (no xUnit adapter package).
- Add the project to `src/MiniMate.sln` with `--solution-folder tests`.

## Levels — test each thing once, at the lowest level that can fail

| Level | What | Not |
|---|---|---|
| xUnit | Domain records/logic, Application services, state services, mapping | Razor markup |
| bUnit | One component per state: empty/placeholder, data, error; click → state change | Business rules already covered by xUnit |
| E2E | Smoke (each route loads without console/page errors) and 1–3 core flows | Layout details (→ `browser-check`), every state of every component |

E2E is slow and flaky by nature: keep it small. Run it per slice only if a core flow changed, otherwise in CI.

## Conventions

- Names: `Method_Condition_ExpectedBehavior`. One comment line at the top of each class: `// Tests for X — covers: …`.
- Arrange/Act/Assert, no logic in tests, `[Theory]` for value tables.
- **HTTP**: never real network. Services take `HttpClient`, so test with a `StubHttpMessageHandler` (fixed status + body, records requests) — see `tests/MiniMate.Location.Tests`. No mocking library needed for that.
- **NSubstitute** for interfaces (`IWeatherService`, `IClothingService`, platform services). Do not mock domain records or the class under test.
- **Localization**: `FakeLocalizer<T>` returns the key as text, so assertions use keys not translations. Do not assert on German/English text in unit tests; E2E may assert on German UI text (context locale `de-AT`).
- **Culture**: anything that sets `CultureInfo.*` is process-wide → put it in a `[Collection("Culture")]` with `DisableParallelization` and restore the culture in `Dispose`. Code that formats numbers must stay culture-invariant for URLs/JSON (there is a test for it) and culture-aware for display (`4,5°C` in German).
- **bUnit**: `TestContext`, register the real small services plus fakes in `Services`; `JSInterop.Mode = JSRuntimeMode.Loose` when a component calls JS. No bUnit for MAUI — test the service instead.
- Time/randomness: no `DateTime.Now` assertions; `WeatherData.LocalTime` is derived from UtcNow, assert only structure.
- Never skip or comment out a failing test; never loosen an assertion just to get green — say so if the test is wrong.

## E2E (Playwright)

- `WebAppFixture` starts `dotnet run --project src/MiniMate.Web` on a free port (or uses `MINIMATE_BASE_URL`, e.g. a published build served statically) and one Chromium for all tests; each test gets its own `IBrowserContext` (`NewContextAsync`: `de-AT`, phone viewport, Vienna geolocation granted).
- All external APIs are stubbed with `context.RouteAsync` (`ExternalApiStubs`): Open-Meteo forecast/geocoding and Nominatim. Add a stub there when a new external call appears — a test that reaches the real internet is a bug.
- Selectors: role/label first (`GetByRole`), then stable CSS classes already in the markup. For elements without a stable handle add `data-testid` to the component rather than a fragile selector.
- Blazor WASM start is slow (first load): wait for a concrete element with a generous timeout (60 s), never `Task.Delay`.
- Console errors fail the smoke test. Known harmless errors must be filtered explicitly with a comment, not by ignoring all.
- First-time browser install: `powershell tests/MiniMate.E2E.Tests/bin/Debug/net10.0/playwright.ps1 install chromium` (CI: `--with-deps`).
- All E2E tests carry `[Trait("Category", "E2E")]`.

## Commands

```bash
dotnet test src/MiniMate.sln --filter "Category!=E2E"          # all unit + component tests (fast; default for build-fixer)
dotnet test tests/MiniMate.Weather.Tests                        # one module
dotnet test tests/MiniMate.Weather.Tests --filter "FullyQualifiedName~WeatherServiceTests"
dotnet test tests/MiniMate.E2E.Tests                            # E2E (starts the host, ~10 s after first build)
```

## Checklist for a new test

1. Which level is the lowest that can fail for this behaviour?
2. Happy path, one edge (empty/boundary/null), one failure (HTTP error, invalid input).
3. No network, no real clock/culture dependence, no shared mutable state.
4. Runs green in isolation and together with the rest.
