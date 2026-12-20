---
name: browser-check
description: How to look at the running MiniMate web app in a real browser for visual checks — start the Blazor WASM host, drive it with Claude in Chrome (mcp__claude-in-chrome__*) or the built-in browser, fall back to Playwright/Chromium screenshots, which pages/viewports/languages to cover, and what to look for (layout, console errors, texts, kid-friendliness). Use before reporting a UI change as done, and in the visual-checker agent.
---

# Browser check (web host)

## Start the app

```bash
dotnet run --project src/MiniMate.Web --urls http://localhost:5080   # run in background; note the process id and stop it afterwards
```
Wait until the URL answers (`curl -s -o /dev/null -w "%{http_code}" http://localhost:5080`).

## Pick the browser tool (first available)

1. **Claude in Chrome** (`mcp__claude-in-chrome__*`; load its tools via ToolSearch and read the `chrome-browser` skill first): open a new tab, navigate, resize, screenshot, read console.
2. **Built-in browser** (`mcp__Claude_Browser__*`; `built-in-browser` skill).
3. **Playwright + Chromium fallback** (no MCP browser available):
   `npx playwright install chromium` once, then a small script in the scratchpad/temp dir (never in the repo) that opens the URL with `page.setViewportSize`, waits for Blazor (`await page.waitForSelector('#app > *')` / network idle), saves `page.screenshot({path, fullPage:true})` and logs `page.on('console'|'pageerror')`.
   If none works, say so — do not judge pages you did not see.

## Coverage

- Pages: Home, Weather, Clothing, Calendar, Profile (+ location search on Weather).
- Viewports: phone 390×844, tablet 768×1024, desktop 1366×768.
- Languages: German (default) and English (switch via the app's language control; culture is kept in localStorage `blazorCulture`).
- States: loading, data loaded, empty, error (e.g. block the Open-Meteo request or use an unknown city), location denied.
- Screenshots go to the temp/scratchpad dir (or `artifacts/screenshots/`, gitignored), never into tracked source folders.

## What to look for

Layout overlap/clipping/horizontal scroll, touch targets < 44 px, module colour identity matches `DESIGN_SYSTEM.md`, raw resource keys or mixed languages, console errors/404s (`_content/...` assets!), emoji/icon rendering, readable contrast, child-friendly wording. Android WebView is checked separately (see `maui-android`).
