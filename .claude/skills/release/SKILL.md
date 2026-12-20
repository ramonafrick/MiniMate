---
name: release
description: Building and shipping MiniMate — web publish of the Blazor WASM host (base href, static hosting, GitHub Pages), GitHub Actions CI (build, format, tests, optional APK artifact), versioning and the Android APK release checklist. Use when setting up CI/CD, preparing a release, publishing the web app, or distributing an APK.
---

# Release and deployment

**Pushing, tagging, creating releases or enabling Pages only after explicit user confirmation.** No `.github/workflows/` files are committed yet (the folder exists but is empty) — verify before assuming CI.

## Web (Blazor WASM)

```bash
dotnet publish src/MiniMate.Web -c Release -o artifacts/web
```
Output `artifacts/web/wwwroot`. For GitHub Pages under a repo sub-path: set `<base href="/MiniMate/">` in `wwwroot/index.html`, add `.nojekyll` and a `404.html` copy of `index.html` (SPA routing). Test the published output with a static server, not only `dotnet run`.

## CI sketch (`.github/workflows/ci.yml`)

- `windows-latest` or `ubuntu-latest` + `actions/setup-dotnet` (10.0.x).
- `dotnet build src/MiniMate.Web` and module projects; `dotnet format … --verify-no-changes`; `dotnet test src/MiniMate.sln --filter "Category!=E2E"`.
- E2E job (separate, after build): `playwright.ps1 install --with-deps chromium`, then `dotnet test tests/MiniMate.E2E.Tests` (starts the host itself) — or publish the web app, serve it statically and set `MINIMATE_BASE_URL`. See `testing`.
- Optional job `android`: `dotnet workload install maui-android`, `dotnet publish src/MiniMate.Maui -f net10.0-android -c Release`, upload the APK as artifact; keystore from secrets only.

## APK release checklist

1. Change `ApplicationId`, `ApplicationTitle`, bump `ApplicationVersion` + `ApplicationDisplayVersion` in `MiniMate.Maui.csproj`.
2. Release build, signed (see `maui-android`), installed and smoke-tested on a real device: start, weather with location permission granted *and* denied, language switch, offline behaviour.
3. German and English texts complete (`localization`).
4. No secrets/keystore in the repo; `git status` clean.
5. Tag + GitHub release with APK only after user confirmation.
