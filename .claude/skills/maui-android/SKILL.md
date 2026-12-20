---
name: maui-android
description: MiniMate MAUI Blazor Hybrid host and Android APK — MiniMate.Maui project layout, Android-specific csproj settings (Debug emulator vs Release APK), building and signing an APK, installing via adb, emulator/device testing, permissions (location, internet) in AndroidManifest.xml, MAUI platform services (MauiGeolocationService, MauiPreferencesService), MauiAsset for module wwwroot, and common Android pitfalls. Use when building/running the Android app, producing an APK, touching MiniMate.Maui, platform services, or the manifest.
---

# MAUI host and Android APK

Project: `src/MiniMate.Maui` (Blazor Hybrid, `net10.0-android;ios;maccatalyst` + windows on Windows). Android min SDK 24. `AndroidPackageFormat` is `apk`. ApplicationId is `io.github.ramonafrick.minimate` — never change it after the first distributed release (Android treats another id as another app).

## Build and run

```bash
# prerequisites: dotnet workload install maui-android ; Android SDK + JDK (Visual Studio installer or Android Studio)
dotnet build src/MiniMate.Maui -f net10.0-android                 # Debug
dotnet build src/MiniMate.Maui -f net10.0-android -t:Run          # deploy to running emulator/device
dotnet publish src/MiniMate.Maui -f net10.0-android -c Release    # APK in bin/Release/net10.0-android/publish/ (or bin/.../*-Signed.apk)
adb devices
adb install -r path/to/io.github.ramonafrick.minimate-Signed.apk
adb logcat | grep -i -E "minimate|dotnet|mono"                    # runtime errors
```

Debug uses fast deployment/shared runtime (`EmbedAssembliesIntoApk=false`) — a Debug APK does **not** run standalone on another device. For sharing/testing on a real phone, always build **Release** (assemblies embedded, SDK-only linking, no AOT).

## Signing

Release APKs for direct install need a keystore. Create once (`keytool -genkey -v -keystore minimate.keystore -alias minimate -keyalg RSA -keysize 2048 -validity 10000`), pass via `-p:AndroidKeyStore=true -p:AndroidSigningKeyStore=… -p:AndroidSigningKeyAlias=… -p:AndroidSigningKeyPass=env:… -p:AndroidSigningStorePass=env:…`. **Never commit the keystore or passwords** (check `.gitignore`; use env vars / CI secrets).

## Manifest and permissions

`Platforms/Android/AndroidManifest.xml` must declare `INTERNET`, `ACCESS_NETWORK_STATE`, and for GPS `ACCESS_COARSE_LOCATION`/`ACCESS_FINE_LOCATION`. Runtime permission requests happen in `MauiGeolocationService` (MAUI `Permissions` API). Cleartext HTTP is off by default — all APIs must use HTTPS (Open-Meteo does).

## Platform services

Interfaces live in the modules' `Application/Contracts`; MAUI implements them in `src/MiniMate.Maui/Services/` (`MauiGeolocationService`, `MauiPreferencesService`) and registers them in `MauiProgram.cs`. The web counterparts use JS interop. When a module adds a platform capability, implement **both**.

## Blazor in MAUI

- `BlazorWebView` serves `wwwroot` of the app; module static assets are not automatic — add `MauiAsset` entries with `LogicalName="_content\MiniMate.Modules.<X>\…"` (see Clothing in the csproj).
- No `Program.cs`-style JS culture bootstrap: culture comes from preferences.
- Components must be platform-neutral (`blazor-ui`).

## Pitfalls

- First build is slow; `obj/`/`bin/` hold `tmpclaude-*` cwd files that are gitignored — don't add them.
- Missing Android SDK/JDK → error `XA5300`; set `-p:AndroidSdkDirectory=…` / `JavaSdkDirectory`.
- Emulator without Google APIs/location: set a mock location in the emulator controls before testing geolocation.
- `ApplicationVersion` (integer) must increase for every APK that replaces an installed one.
