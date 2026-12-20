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

- Die `ApplicationId` ist `io.github.ramonafrick.minimate` (in `src/MiniMate.Maui/MiniMate.Maui.csproj`). Nach dem ersten verteilten Release nie mehr ändern, sonst gilt es als andere App.
- Die APK muss auf einem echten Gerät getestet werden (Standort erlaubt und verweigert, Sprache, Offline).

## 3. Repository-Schutz (Rulesets)

Beide Rulesets liegen unter Settings → Rules → Rulesets und sind auf **Active** gestellt. Bypass für beide: Rolle **Repository admin**, Modus **Always**.

### Android release tags

- Ziel: Tags nach dem Muster `android-v*`.
- Regeln: Restrict creations, Restrict updates, Restrict deletions.
- Wirkung: Ein Release-Tag löst den signierten Build mit den Keystore-Secrets aus. Nur Admins dürfen Tags anlegen, verschieben oder löschen. Ein veröffentlichtes Release bleibt unverändert.
- Einen Tag als Admin zu löschen oder zu verschieben ist trotzdem möglich (Bypass). Dabei auch das zugehörige GitHub Release löschen.

### Protect main

- Ziel: Standard-Branch `main`.
- Regeln: Restrict deletions, Block force pushes.
- Wirkung: `main` kann nicht gelöscht und die Historie nicht überschrieben werden. Direkte Pushes bleiben möglich.
- Require status checks to pass (aktiv): `build`, `test-fast`, `gitleaks`, `nuget-vulnerable`, `trivy-fs` (alle von GitHub Actions). `test-integration` (E2E) ist bewusst nicht dabei, weil er nur bei Pushes auf `main` läuft und einen Pull Request sonst dauerhaft blockiert.
- Direkte Pushes auf `main` gehen nur durch den Admin-Bypass (GitHub meldet dann "Bypassed rule violations"). Ohne Bypass müssten Änderungen über einen Branch mit grünen Checks kommen.

### Falls ein Push abgelehnt wird

Meldet `git push` "Repository rule violations", ist der Bypass nicht richtig gesetzt: Rolle Repository admin, Modus **Always**.
