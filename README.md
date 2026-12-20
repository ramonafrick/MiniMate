<div align="center">

<img src="src/MiniMate.Web/wwwroot/icon-192.png" alt="MiniMate app icon: a friendly green and purple M with a smiling face" width="128" />

# MiniMate

**Your daily companion: check the weather, know what to wear.**

A modular web and Android app with useful everyday tools, designed to help kids make smart daily decisions.

[![CI](https://github.com/ramonafrick/MiniMate/actions/workflows/ci.yml/badge.svg)](https://github.com/ramonafrick/MiniMate/actions/workflows/ci.yml)
[![Pages](https://github.com/ramonafrick/MiniMate/actions/workflows/pages.yml/badge.svg)](https://github.com/ramonafrick/MiniMate/actions/workflows/pages.yml)

### [▶ Open MiniMate](https://ramonafrick.github.io/MiniMate/)

*Runs in the browser in German and English. Nothing to install.*

</div>

## What is it?

MiniMate combines small practical modules in one friendly interface. Pick a place or use your location, see the current weather on a weather avatar, and get a clothing recommendation that fits. Each module is developed independently and can be extended separately.

<table>
  <tr>
    <td width="45%"><img src="docs/images/home.png" alt="Home page: greeting 'Hello Max, nice to see you' with the MiniMate mascot and a navigation menu" /></td>
    <td width="25%"><img src="docs/images/clothing.png" alt="Weather page: a boy in a yellow jacket for cool weather and the recommended clothing: jacket, sweater, long pants, sneakers" /></td>
    <td width="30%"><img src="docs/images/forecast.png" alt="24-hour and 7-day forecast with temperature, rain probability and rain intensity" /></td>
  </tr>
  <tr>
    <td align="center"><b>Say hello</b></td>
    <td align="center"><b>Know what to wear</b></td>
    <td align="center"><b>See what is coming</b></td>
  </tr>
</table>

## Modules

| Module | What it does |
|---|---|
| 🌤️ **Weather** | Current weather and a weather avatar, with location search |
| 👕 **Clothing** | Clothing recommendations based on the weather |
| 📍 **Location** | Place search with autocomplete and GPS location |
| 👤 **Profile** | User profile |
| 📅 **Calendar** | Calendar and events |
| 🏠 **Home** | Start page that brings the modules together |

## Features

- 📱 **Responsive** for phones, tablets and desktops
- 🔍 **Place search** with autocomplete and GPS location worldwide
- 👕 **Clothing tips** that follow the weather
- 🌍 **German and English**, switchable at any time
- 👶 **Kid-friendly** interface with smooth animations
- ⚡ **Fast and light**, runs completely client-side

## Ways to use it

| Way | For | How |
|---|---|---|
| **Online** | Any browser | Open [ramonafrick.github.io/MiniMate](https://ramonafrick.github.io/MiniMate/) |
| **Android app** | Phones and tablets | Download the APK from the [Releases page](https://github.com/ramonafrick/MiniMate/releases) |

**Android:** the newest version is at the top. Versions with a suffix such as `-rc1` are pre-releases. Open the APK on your phone. Android asks once to allow installing from this source. The app needs internet for the weather and, for weather where you are, the location permission.

## Under the hood

MiniMate is a client-side app: C# compiled to WebAssembly, served as static files, plus the same modules inside a .NET MAUI Blazor Hybrid app for Android. There is no own server and no database.

| | |
|---|---|
| **Platform** | .NET 10, C# 14, Blazor WebAssembly |
| **UI** | Razor components with code-behind, CSS isolation, German and English `.resx` |
| **Architecture** | Modular Clean Architecture with one project per module, two hosts: Blazor WebAssembly (web) and .NET MAUI Blazor Hybrid (Android) |
| **External APIs** | [Open-Meteo](https://open-meteo.com/) (weather and geocoding), Nominatim (place names), browser and Android geolocation |
| **Tests** | xUnit, bUnit, NSubstitute, Playwright for .NET (E2E with stubbed external APIs) |
| **Delivery** | GitHub Actions, GitHub Pages, a signed APK attached to GitHub Releases |

### Hosts and modules

Both hosts reference all modules and register them with one `Add<Module>Module()` call each. Modules depend on each other in one direction only.

```mermaid
flowchart LR
  web["MiniMate.Web<br/>Blazor WebAssembly"] -- registers --> modules
  maui["MiniMate.Maui<br/>Android, Blazor Hybrid"] -- registers --> modules

  subgraph modules["Modules (src/Modules)"]
    home["Home"] --> profile["Profile"]
    profile --> location["Location"]
    weather["Weather"] --> location
    clothing["Clothing"] --> weather
    calendar["Calendar"] --> weather
  end
```

### Inside a module

Every module has the same layers as folders in one project. The UI depends on the application layer, the application layer on the domain, and the infrastructure implements the interfaces of the application layer.

```mermaid
flowchart TB
  ui["UI<br/>Razor components, code-behind, CSS isolation"] --> app["Application<br/>services, contracts, use cases"]
  app --> domain["Domain<br/>business rules and entities"]
  infra["Infrastructure<br/>HTTP clients, platform services"] -. implements .-> app
```

### What happens when you ask for the weather

```mermaid
sequenceDiagram
  actor Kid
  participant UI as Weather UI
  participant Loc as LocationService
  participant Wx as WeatherService
  participant Clo as ClothingService
  participant API as Open-Meteo / Nominatim

  Kid->>UI: taps "My location" or picks a place
  UI->>Loc: resolve place or GPS position
  Loc->>API: geocoding request
  API-->>Loc: coordinates and place name
  UI->>Wx: get weather for the place
  Wx->>API: forecast request
  API-->>Wx: temperature, wind, weather code
  Wx-->>UI: weather data
  UI->>Clo: recommend clothing for the weather
  Clo-->>UI: recommendation
  UI-->>Kid: weather avatar and what to wear
```

### Quality gates on every push

- Unit and component tests for services, weather data and the weather avatar
- Playwright end-to-end flows in a real browser, with Open-Meteo and Nominatim stubbed
- `dotnet format --verify-no-changes`, build without warnings
- Security gate: secret scan (gitleaks), vulnerable NuGet packages, Trivy filesystem scan
- Every GitHub Action is pinned to a commit SHA, Dependabot keeps them current

The project is built with AI pair programming: the `.claude/` folder holds the skills and agents ([Claude Code](https://claude.com/claude-code)) that know the architecture, the design system and the test conventions.

## Run it locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/ramonafrick/MiniMate.git
cd MiniMate
dotnet watch --project src/MiniMate.Web
```

```bash
dotnet test src/MiniMate.sln --filter "Category!=E2E"          # unit and component tests
dotnet test tests/MiniMate.E2E.Tests                        # Playwright E2E (install the browsers once)
```

The Android host `src/MiniMate.Maui` needs the .NET MAUI Android workload and is not part of the CI solution filter. Release and setup notes (signing, tags, GitHub Pages): [docs/Release.md](docs/Release.md) (German).

## License

[MIT](LICENSE) © 2026 ramonafrick
