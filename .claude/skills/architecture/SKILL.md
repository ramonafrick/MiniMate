---
name: architecture
description: MiniMate's modular Clean Architecture — one project per module under src/Modules (Domain/Application/UI folders inside the project), two hosts (MiniMate.Web Blazor WASM, MiniMate.Maui Blazor Hybrid), module registration via Add<X>Module(), dependency direction (Location ← Weather ← Clothing), where a new class/component/resource belongs, and how to add a module. Use before creating any new file or project, when deciding where code goes, or when a dependency between modules seems necessary.
---

# Architecture — modular monolith, two hosts

Overview: `README.md`, design: `src/MiniMate.Web/DESIGN_SYSTEM.md`. Verify the real structure in the repo before relying on this file.

## Layout

```
src/
  MiniMate.sln
  MiniMate.Web/            Blazor WASM host: Program.cs, App.razor, Layout/, Home/, Pages/, wwwroot/
  MiniMate.Maui/           MAUI Blazor Hybrid host (Android, iOS, MacCatalyst, Windows): MauiProgram.cs, Services/, Platforms/
  Modules/
    MiniMate.Modules.<X>/  Home, Location, Weather, Clothing, Calendar, Profile
      Domain/              entities, value objects (no dependencies)
      Application/         Contracts/ (interfaces), Models/ (DTOs), Services/
      UI/Components/       Razor components, code-behind (.razor.cs), CSS isolation (.razor.css)
      Resources/           <X>Resources.resx / .en.resx + Designer.cs
      <X>ModuleExtensions.cs   Add<X>Module(this IServiceCollection)
      wwwroot/             module static assets (served as _content/<project>/…)
tests/                     MiniMate.<Module>.Tests (xUnit + bUnit per module with logic), MiniMate.E2E.Tests (Playwright) — see `testing`
```


Each module is a **Razor SDK project** (`Microsoft.NET.Sdk.Razor`, net10.0) that contains its own Domain, Application and UI folders. Modules do not reference the hosts.

## Dependency rules

- Hosts → all modules. Modules never → hosts. Test projects → modules (never the reverse, never → hosts except E2E, which drives the running Web host).
- Module → module only where it already exists: `Weather → Location`, `Clothing → Weather`. No cycles. A new cross-module dependency needs a reason; prefer a contract (interface) in the lower module.
- Inside a module: `Domain` has no dependencies; `Application` → `Domain`; `UI` → `Application`. Domain/Application must not use Razor/JS types.
- Platform differences (geolocation, preferences, storage) are interfaces in the module's `Application/Contracts`; **implementations live in the host** (`MiniMate.Web` JS interop, `MiniMate.Maui/Services/Maui*Service.cs`).

## Where does it go?

| Thing | Place |
|---|---|
| Business concept / rule | module `Domain/` |
| Interface, DTO, API model, service | module `Application/{Contracts,Models,Services}` |
| Razor component + code-behind + CSS | module `UI/Components/` |
| Translatable text | module `Resources/` (see `localization`) |
| Service registration | module `Add<X>Module()`; hosts only call it and add platform implementations |
| App shell, nav, routing, layout | the host (`MiniMate.Web/Layout`, `MiniMate.Maui/Components/Layout`) |
| Android-/iOS-specific code | `MiniMate.Maui/Platforms/<os>` (see `maui-android`) |

## Host registration (keep both hosts in sync)

Both `MiniMate.Web/Program.cs` and `MiniMate.Maui/MauiProgram.cs` call `AddLocalization()` and every `Add<X>Module()` (order: Location before Weather before Clothing). A new module or service must be wired into **both** hosts, referenced from both csproj files, and its routable pages added to the router's `AdditionalAssemblies` if the host uses one. Module `wwwroot` assets are copied into the MAUI app via `MauiAsset` in `MiniMate.Maui.csproj` (see Clothing).

## Adding a module

1. `MiniMate.Modules.<Name>` project (copy a small module's csproj), add to `MiniMate.sln`.
2. Domain/Application/UI/Resources folders, `<Name>ModuleExtensions.cs`, `_Imports.razor`.
3. Reference from both hosts, register in both, add a nav entry and a module colour (`DESIGN_SYSTEM.md`).
4. Resources in German and English.
5. Once the module has logic: `tests/MiniMate.<Name>.Tests` (see `testing`).
