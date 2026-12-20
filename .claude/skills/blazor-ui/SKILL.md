---
name: blazor-ui
description: Blazor component conventions for MiniMate modules and both hosts (Web WASM and MAUI BlazorWebView) — code-behind pattern, CSS isolation, design-system tokens and per-module colours, kid-friendly UI, routing, platform-neutral components, JS interop, accessibility, and asset paths (_content). Use when creating or changing Razor components, styles, layouts, or pages.
---

# Blazor UI — module components, shared by Web and MAUI

Design source of truth: `src/MiniMate.Web/DESIGN_SYSTEM.md` (read it before styling: colours, spacing, typography, per-module colour identity). Placement: `architecture`. Texts: `localization`.

## Rules

1. Components live in the module's `UI/Components/` with **code-behind** (`Foo.razor` + `Foo.razor.cs`) and **CSS isolation** (`Foo.razor.css`). No inline `<style>`, little inline styling.
2. Components must run in **both** hosts (WASM and MAUI BlazorWebView). No direct `window`/`localStorage`/browser-only API in components: go through an interface in `Application/Contracts` (e.g. geolocation, preferences) whose implementation the host provides. JS interop only inside such a host implementation.
3. Use the design tokens (CSS variables) from the design system; each module keeps its own colour identity (Weather blue, Calendar purple, Profile green, Clothing orange, Home pink).
4. Kid-friendly: large touch targets (≥ 44 px), short friendly texts, emojis/icons as supporting cues, never colour as the only signal, readable contrast.
5. All text from `IStringLocalizer<XResources>` — never hard-coded (see `localization`).
6. Static assets of a module: reference as `_content/MiniMate.Modules.<X>/…`. In MAUI they must be included as `MauiAsset` (see `maui-android`).
7. Parameters: `[Parameter]` + `EventCallback` for output; keep components small, move logic into the code-behind or an Application service.
8. Always handle the loading, empty and error states of async data (weather, location) visibly.
9. Responsive: phone first (MAUI Android is a target), then desktop.

## Code-behind sketch

```csharp
public partial class FooComponent
{
    [Inject] private IFooService Service { get; set; } = default!;
    [Inject] private IStringLocalizer<FooResources> L { get; set; } = default!;
    [Parameter] public string? City { get; set; }
}
```

Match the existing components (e.g. `Modules.Weather/UI/Components/WeatherComponent.razor.cs`) rather than this sketch if they differ.

## Checking a UI change

Run the web host (`dotnet run --project src/MiniMate.Web`), check the page in German and English at phone and desktop width, and check the browser console for errors. For Android see `maui-android`.
