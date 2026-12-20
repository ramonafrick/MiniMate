using Microsoft.Extensions.Localization;

namespace MiniMate.Clothing.Tests;

/// <summary>Returns the resource key as text, so tests assert on keys instead of translated strings.</summary>
public sealed class FakeLocalizer<T> : IStringLocalizer<T>
{
    public LocalizedString this[string name] => new(name, name);
    public LocalizedString this[string name, params object[] arguments] => new(name, name);
    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
}
