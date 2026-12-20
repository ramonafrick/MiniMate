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

## CI (`.github/workflows/ci.yml`)

One workflow, two job groups, runs on push to `main`, on PRs and manually. Solution filter `src/MiniMate.CI.slnf` = web host + modules + tests (the MAUI host needs workloads and is not part of it). SDK from `global.json`.

- **build-and-test**: `runner-smoke` (toolchain), `build` (restore, `dotnet format --verify-no-changes`, Release build) → `test-fast` (`Category!=E2E`) → `test-integration` (Playwright E2E, **only on push to main**, installs Chromium with `playwright.ps1 install --with-deps`), `pin-lookup` (manual: every action pinned to a commit SHA, `.github/scripts/check-pins.sh`).
- **security-gate**: `gitleaks` (full history), `nuget-vulnerable` (`dotnet list package --vulnerable --include-transitive`, fails on any finding), `security-exceptions` (validates `.trivyignore`: reason comment + `exp:` date, not expired, max 90 days) → `trivy-fs` (HIGH/CRITICAL, unfixed ignored, uses `.trivyignore`). No `trivy-image`: there is no container image.
- Rules: all actions pinned by SHA with the version as comment (Dependabot updates them weekly, also NuGet), `permissions: contents: read`, `persist-credentials: false`. Resolve a tag to a SHA with `git ls-remote --tags https://github.com/<owner>/<repo>.git`.
- A vulnerable NuGet package is fixed by updating it (keep Microsoft.* on the same 10.0.x patch); only if impossible add a justified, expiring entry to `.trivyignore`.
- Delivery workflows (separate files): `pages.yml` (after green CI on main: publish, `deploy/finish-site.sh <wwwroot> /MiniMate/`, verify, deploy to GitHub Pages; needs Settings > Pages > Source "GitHub Actions") and `android.yml` (build check on MAUI/module changes; tag `android-v<x.y.z>[-suffix]` = signed APK on a GitHub Release; secrets `ANDROID_KEYSTORE_BASE64`, `ANDROID_KEY_ALIAS`, `ANDROID_KEYSTORE_PASSWORD`). One-time setup for the user: `docs/Release.md`.

## APK release checklist

1. Change `ApplicationId`, `ApplicationTitle`, bump `ApplicationVersion` + `ApplicationDisplayVersion` in `MiniMate.Maui.csproj`.
2. Release build, signed (see `maui-android`), installed and smoke-tested on a real device: start, weather with location permission granted *and* denied, language switch, offline behaviour.
3. German and English texts complete (`localization`).
4. No secrets/keystore in the repo; `git status` clean.
5. Tag + GitHub release with APK only after user confirmation.
