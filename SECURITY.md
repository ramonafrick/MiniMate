# Security Policy

MiniMate is used by children, so privacy and security matter to us.

## Reporting a vulnerability

Please **do not open a public issue** for security problems.

Report privately through GitHub: [Report a vulnerability](https://github.com/ramonafrick/MiniMate/security/advisories/new) (Security tab → *Report a vulnerability*).

Please include what you found, how to reproduce it and which version or commit is affected. This is a hobby project maintained by one person: expect a first answer within about a week.

## Supported versions

Only the newest release and the current `main` branch receive fixes.

## What the app does with data

- MiniMate has **no own server, no database and no accounts**. It runs in the browser (WebAssembly) or in the Android app.
- **Stored on the device only:** the chosen language and theme, and the local profile. Nothing is sent to us.
- **Location** is only read after the user allows it. Coordinates are sent to these services to get the weather and a place name:
  - [Open-Meteo](https://open-meteo.com/): forecast and place search
  - [Nominatim / OpenStreetMap](https://nominatim.org/): place name for coordinates
- **If GPS times out**, the app falls back to an approximate location based on the IP address, using ip-api.com.
- The web page loads fonts and scripts from third-party hosts (Google Fonts, Microsoft Azure Maps), so those hosts see the visitor's IP address.

## Android app and signing

- Release APKs are built by GitHub Actions and signed with a private key that is kept only in GitHub repository secrets. The key is never committed.
- Permissions: internet and precise location.
- Verify a download: the SHA-256 of each APK is shown in the job summary of the release workflow run.

## Supply chain

Every push runs a secret scan (gitleaks), a check for vulnerable NuGet packages and a Trivy filesystem scan. GitHub Actions are pinned to commit SHAs and kept current by Dependabot.
