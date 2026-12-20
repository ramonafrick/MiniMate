# Release: Web (GitHub Pages) und Android-APK

Die Web-App und die APK werden von GitHub Actions gebaut. Beides braucht eine einmalige Einrichtung auf GitHub.

## 1. Web: GitHub Pages

1. Repository auf GitHub öffnen: **Settings → Pages → Build and deployment → Source: "GitHub Actions"**.
2. Fertig. Nach jedem grünen CI-Lauf auf `main` veröffentlicht der Workflow *Pages* die Seite unter
   **https://ramonafrick.github.io/MiniMate/**. Manuell starten: Actions → Pages → *Run workflow*.

Was der Workflow macht: `dotnet publish`, danach `deploy/finish-site.sh` (Base-Pfad `/MiniMate/`, Service-Worker-Hash, `404.html`, `.nojekyll`) und eine zweite Prüfung der Ergebnisse.

## 2. Android: signierte APK

Ohne Secrets baut der Workflow *Android* bei Änderungen am MAUI-Host nur zur Kontrolle und legt eine **debug-signierte** APK als Artifact ab (nicht zum Verteilen). Für eine echte Release-APK brauchst du einen Keystore.

### Keystore einmalig erzeugen (lokal, nie committen)

```powershell
keytool -genkeypair -v -keystore minimate.keystore -alias minimate -keyalg RSA -keysize 2048 -validity 10000
```

Store- und Key-Passwort identisch wählen (der Workflow nutzt ein Passwort für beides). **Keystore und Passwort sicher aufbewahren**: Ohne denselben Schlüssel lässt sich eine installierte App nicht mehr aktualisieren.

Keystore als Base64 in die Zwischenablage:

```powershell
[Convert]::ToBase64String([IO.File]::ReadAllBytes("minimate.keystore")) | Set-Clipboard
```

### Drei Secrets anlegen

GitHub: **Settings → Secrets and variables → Actions → New repository secret**

| Name | Inhalt |
|---|---|
| `ANDROID_KEYSTORE_BASE64` | der Base64-Text aus der Zwischenablage |
| `ANDROID_KEY_ALIAS` | `minimate` (der Alias aus dem Befehl oben) |
| `ANDROID_KEYSTORE_PASSWORD` | das gewählte Passwort |

### APK veröffentlichen

```bash
git tag android-v0.1.0-rc1      # Suffix = Vorab-Version, darf von jedem Branch kommen
git push origin android-v0.1.0-rc1

git tag android-v1.0.0          # ohne Suffix = finale Version, nur auf main mit grünem CI
git push origin android-v1.0.0
```

Der Workflow baut die signierte APK, prüft Signatur und Berechtigungen (Internet, Standort) und hängt sie an ein **GitHub Release** (`MiniMate-<version>.apk`). Die Download-Seite ist die Releases-Seite des Repositories.

### Vor dem ersten echten Release

- `ApplicationId` in `src/MiniMate.Maui/MiniMate.Maui.csproj` ist noch der Vorlagenwert `com.companyname.minimate.maui`. Vor dem ersten verteilten Release ändern, danach nie mehr (sonst gilt es als andere App).
- Die APK muss auf einem echten Gerät getestet werden (Standort erlaubt und verweigert, Sprache, Offline).
