---
name: orchestrate
description: >
  Full development workflow for a feature, run end-to-end in 9 gated phases:
  Clarify (grill-me) → Plan (vertical slices) → Implement (per slice,
  code+tests) → Build (loop to green) → Verify (real-browser visual
  check via Claude in Chrome/Chromium) → Review (quality+security, severity-picked fixes)
  → Document → Update relevant project guidance → Audit changed guidance
  for size/SRP. Human approval gates after Clarify and after Plan. Invoke
  with /orchestrate [feature description].
disable-model-invocation: true
---

# Orchestrator: Full Development Workflow

Task/feature: $ARGUMENTS

Run the 9 phases in order. Delegated phases may isolate context. Use only agents that are available, and do not claim model or tool capabilities that do not exist in the current environment. Phases that are not delegated (1, 8, 9, all HITL gates) run in the current session model.

| Phase | Name | Model | How |
|---|---|---|---|
| 1 | Clarify | session model | `grill-me` skill, inline (needs AskUserQuestion) |
| — | **HITL gate** | — | AskUserQuestion: approve requirements.md? |
| 2 | Plan | session model or an available Plan agent | modules and vertical slices |
| — | **HITL gate** | — | AskUserQuestion: approve plan.md, which slice first? |
| 3+4 | Implement + Build (per slice, loop) | Sonnet / Haiku | small slice: inline (see "Lean mode"); otherwise agent `implementer` → agent `build-fixer` |
| 5 | Verify (visual, real browser) | Sonnet | agent `visual-checker` (only if visible UI changed) |
| 6 | Review | Sonnet | agents `code-reviewer` + `security-reviewer` in parallel |
| 7 | Documentation | Sonnet | agent `docs-writer` |
| 8 | Long-term memory | session model | inline, updates the project's `.claude/` |
| 9 | Size/SRP audit | session model | inline |

Before starting: determine from the `architecture` skill and the repository which projects are affected (modules under `src/Modules`, `MiniMate.Web`, `MiniMate.Maui`). A feature normally has to work in both hosts (Web and Android APK); ask only about host or scope decisions that cannot be derived from the request.

Project skills (name them per slice in the phase 2 plan; the agents load them through their `skills:` frontmatter): `architecture` (modules, dependencies, hosts), `dotnet10` (C#/CLI), `blazor-ui` (components, design system), `localization` (texts), `maui-android` (MAUI host, APK), `browser-check` (visual check in a browser), `testing` (xUnit/bUnit/E2E under `tests/`), `release` (CI, web publish, APK release).

---

## PHASE 1: Clarify

Follow the `grill-me` skill for `$ARGUMENTS` (7 areas, `AskUserQuestion`, max. 2 questions per round). Result: `docs/requirements.md`.

**STOP**: Show `docs/requirements.md` and ask explicitly via `AskUserQuestion`: approve and continue to phase 2, or changes? Do not continue without explicit approval.

---

## PHASE 2: Plan (vertical slices)

Create a plan in the current context or use an available Plan agent. Pass along `docs/requirements.md`, the project documents and the `architecture` skill.

Research before planning: for every technical choice that the requirements, code and docs do not settle, check the code, `docs/` and official sources, and record in the plan the options, a recommendation and the sources (file paths, URLs). Do not plan on assumptions; open questions go to the gate below.

A good slice cuts through the projects that are actually affected (Domain → Application → UI → host registration), is testable without the next slice and stays small enough to review. It respects the dependency rules (`Location ← Weather ← Clothing`, modules never reference hosts). A new module only according to the criteria in the `architecture` skill.

Result: `docs/plan.md` with a module overview and per slice: name, goal, projects/files, tests (xUnit/bUnit in `tests/MiniMate.<Module>.Tests`, E2E only if a core flow changes; **pages/states/viewports for the visual check** if visible), acceptance, dependencies. Plus the build and test commands from the repository.

**STOP**: Show the slice table and the open decisions with their options and sources, and ask via `AskUserQuestion`: approve, and which slice first?

---

## PHASE 3+4: Implement → Build (loop per slice)

For each slice, in the approved order:

1. **Implement**: Agent tool, `subagent_type: "implementer"`. Pass the slice definition from plan.md, the relevant section of requirements.md and the affected files. For visible changes include which pages and states the visual check must cover.
2. **Build**: Agent tool, `subagent_type: "build-fixer"`, with the changed files. It loops internally until green or 3 attempts. If the MAUI host or a shared contract changed it also builds `MiniMate.Maui` for Android (reported as "not verified" if the workload or SDK is missing).
3. If build-fixer still reports red after 3 attempts: **STOP**, show the error and ask the user. Do not keep guessing.
4. Commit only if the user asked for it or approved it. Otherwise leave changes uncommitted.
5. Short context reset: note "Slice X done, next: Y", then continue.

Only when all slices are done: continue to phase 5.

---

## PHASE 5: Verify (visual check in a real browser)

Only if a slice changed visible UI (Razor, CSS, SVG, resx). Otherwise skip and mention it in the wrap-up.

1. Agent tool, `subagent_type: "visual-checker"`. Pass the acceptance criteria and the changed components. It starts the web host, opens it in Claude in Chrome (or the built-in browser, or a Playwright/Chromium fallback), and inspects screenshots and console at phone/tablet/desktop width in German and English. MAUI-only changes cannot be checked this way; note them for a manual emulator/device test (`maui-android`).
2. Console errors, 404s on `_content/...` assets or an unreachable page are [MUST] findings. If the cause is clearly in the code, hand it to `build-fixer` first with the error message.
3. Findings from the visual check are **not** fixed immediately; they go into the selection in phase 6.
4. If the checker reports "not verified" areas, add them as [SHOULD] findings.

---

## PHASE 6: Review (quality + security + visual, max. 3 rounds)

Round 1 of at most 3:

1. Dispatch in parallel: agent `code-reviewer` (simplification, consistency, module boundaries) and agent `security-reviewer` (security/SAST, incl. children's data, location, Android manifest and signing material) on all files changed in phases 3+4.
2. Merge the findings of code-reviewer, security-reviewer and visual-checker (phase 5) into one list, sorted by severity ([MUST]/🔴 first). Each finding states its source.
3. `AskUserQuestion` (multiSelect): list each finding as an option (severity, source, short description). The user picks which ones to fix now.
4. Fix the selected findings.
5. Back to **phase 4** (build-fixer) on the changed files. If visual findings were fixed: run **phase 5** again afterwards so the fix is proven on the screenshots.
6. If findings remain open after this round: continue to phase 7 and record them as known limitations.
7. More rounds are possible, but **never more than 3 in total**.

---

## PHASE 7: Documentation

Use `docs-writer` or document directly: pass the plan (if any), the implemented files and findings that were not addressed. Document only behaviour that is actually implemented. Change the README only if setup, usage or public commands are affected. If a new module was added, update the module table in `README.md` (module list) and `src/MiniMate.Web/DESIGN_SYSTEM.md` if the design system changed.

---

## PHASE 8: Long-term memory (project, not personal cross-session memory)

Update project guidance only if the work produced a lasting convention or a proven gotcha. This concerns existing `.claude/` files or `CLAUDE.md`, always written in English. Do not create long-term notes outside the repository.

1. Compare new, proven findings with the existing project guidance and skills.
2. Update only what actually changed or grew: new gotchas, new conventions, new modules/components/files, changed commands, new platform services, Android/APK gotchas. Keep the `architecture` skill's module list and layout current.
3. Add nothing that can already be derived from the code or the git history.

---

## PHASE 9: Size/SRP audit

For each file under `.claude/` touched or created in phase 8:

- **SKILL.md body**: target < 500 lines. Above the limit, split into `references/*.md` and link them one level deep from SKILL.md. Reference files over 100 lines get a table of contents.
- **Project guidance**: keep it concise and focused on its topic. Split only when the size really requires it.
- SRP check: does a file contain several unrelated topics? Then split it by domain.
- Language check: the file is in English (German only for quoted product texts).

---

## Rules

- Never start a slice while the build from previous work is still red.
- Never skip review (phase 6) or tests (part of phase 3). Skip verify (phase 5) only if no visible UI changed.
- HITL gates are turn-based: after the stop the answer ends, and work continues only with a new user message. Silence or a change of topic does not count as approval.
- No assumptions: research first (code, `docs/`, official sources), cite the sources, and present options with a recommendation instead of deciding silently.
- After 2 failed fix attempts on the same problem: stop guessing and involve the user.
- Use delegation only if suitable agents are actually available and useful for the task.
- Do not treat unimplemented parts (e.g. iOS, store release) as existing project state.

---

## Lean mode (small slices)

Delegation re-derives context on every spawn and costs more than it saves for small changes. A slice is **small** if it touches one module, adds or changes only a few files and has no new cross-module dependency, new platform service or new package. For a small slice:

- Implement and test **inline** in the current session (no `implementer`), run `dotnet build src/MiniMate.Web` and `dotnet test tests/MiniMate.<Module>.Tests` yourself; use `build-fixer` only if the loop does not turn green after two attempts.
- Tests still happen (xUnit/bUnit at the lowest level that can fail, see `testing`), reviews still happen (phase 6), the visual check only when UI changed.
- Keep the agents for what profits from isolated context: `code-reviewer` + `security-reviewer` (phase 6), `visual-checker` (phase 5), `docs-writer` (phase 7) and large multi-module slices.

## Tests in the workflow

- Per slice: unit/component tests for the touched module (`dotnet test tests/MiniMate.<Module>.Tests`). The full fast suite is `dotnet test src/MiniMate.sln --filter "Category!=E2E"`.
- E2E (`tests/MiniMate.E2E.Tests`, Playwright): after the last slice, only if a core flow or route changed, and always in CI. Add the E2E case through `test-writer`.
