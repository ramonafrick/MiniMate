---
name: localization
description: MiniMate localization — IStringLocalizer with .resx per module (German default, English *.en.resx), key naming, generated Designer.cs, culture switching (blazorCulture in localStorage on web, preferences on MAUI), and the kid-friendly tone. Use whenever a user-visible string is added or changed.
---

# Localization

German is the default (`X.resx`), English is `X.en.resx`. Every module has `Resources/<Module>Resources.resx` (+ `.en.resx`, `.Designer.cs` generated with `PublicResXFileCodeGenerator`); the Web host and Home have their own (`Home/Resources`, `Layout/Resources/NavigationResources`).

## Rules

- No user-visible text in C# or Razor. Inject `IStringLocalizer<XResources>` and use keys. Add the key to **both** `.resx` and `.en.resx` in the same change.
- Keys: `Area_Element_Purpose` style, matching the keys already in the file. Do not reuse a key for different meaning.
- Keep `.Designer.cs` in sync (edit via the resx designer/generator; a plain text edit of the resx requires updating the Designer.cs property too). The Designer files currently show as modified in git — check the diff before committing them.
- Tone: friendly, short, addressed to children; German with Swiss-neutral wording is fine, no jargon, errors say what to do ("Prüfe dein Internet und versuche es nochmal").
- Dates/numbers/units via `CultureInfo.CurrentUICulture`, not hard-coded formats.
- Culture switching: Web reads `blazorCulture.get` (localStorage) in `Program.cs`, default `de`; MAUI persists through its preferences service. Switching must be consistent in both hosts.
- Weather/clothing text derived from API codes also goes through resources.
