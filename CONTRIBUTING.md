# Contributing to MiniMate

Thanks for your interest! Bug reports, ideas and pull requests are welcome.

## Getting started

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/ramonafrick/MiniMate.git
cd MiniMate
dotnet watch --project src/MiniMate.Web
```

The Android host `src/MiniMate.Maui` additionally needs the .NET MAUI Android workload. It is not part of the CI solution filter.

## Before you open a pull request

Run the same checks as the CI:

```bash
dotnet build src/MiniMate.CI.slnf -c Release
dotnet format src/MiniMate.CI.slnf --verify-no-changes
dotnet test src/MiniMate.sln --filter "Category!=E2E"     # unit and component tests
dotnet test tests/MiniMate.E2E.Tests                      # Playwright E2E, optional locally
```

The build must have no warnings and the format check must be clean.

## Conventions

- **Architecture:** one project per module under `src/Modules`, with Domain, Application, Infrastructure and UI as folders. Module dependencies point one way: Location ← Weather ← Clothing. New code goes into the module it belongs to, not into the hosts.
- **Texts:** every visible string goes into the module's `.resx` files, German (default) and English. No hard-coded UI text.
- **UI:** Razor components with code-behind and CSS isolation. Keep it kid-friendly: simple words, big targets, good contrast.
- **Tests:** new logic gets xUnit tests, new components get bUnit tests, and external APIs are always stubbed. See [`.claude/skills/testing/SKILL.md`](.claude/skills/testing/SKILL.md).
- **Privacy:** no tracking, no accounts, no new third-party requests without discussing it first. MiniMate handles the location of children.

## Pull requests

- Branch from `main`, keep a pull request focused on one change.
- Describe what changed and why. Add a screenshot for visible UI changes, in German and English if texts changed.
- CI must be green: build, tests, format and the security gate.

## Security issues

Please do not report them in public issues. See [SECURITY.md](SECURITY.md).

## License

By contributing you agree that your contribution is licensed under the [MIT License](LICENSE).
