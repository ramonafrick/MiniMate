// Tests for CultureStateService — covers: change notification, no-op on same culture, culture name.
using System.Globalization;
using MiniMate.Modules.Profile.Application.Services;

namespace MiniMate.Profile.Tests;

// Mutates process-wide culture, so it must not run in parallel with other culture-dependent tests.
[Collection("Culture")]
public class CultureStateServiceTests : IDisposable
{
    private readonly CultureInfo _originalCulture = CultureInfo.CurrentUICulture;

    public void Dispose()
    {
        CultureInfo.DefaultThreadCurrentCulture = _originalCulture;
        CultureInfo.DefaultThreadCurrentUICulture = _originalCulture;
        CultureInfo.CurrentCulture = _originalCulture;
        CultureInfo.CurrentUICulture = _originalCulture;
    }

    [Fact]
    public void ChangeCulture_NewCulture_RaisesEventAndUpdatesName()
    {
        var sut = new CultureStateService();
        CultureInfo? received = null;
        sut.CultureChanged += (_, c) => received = c;
        var target = new CultureInfo(_originalCulture.TwoLetterISOLanguageName == "en" ? "de" : "en");

        sut.ChangeCulture(target);

        Assert.Equal(target.Name, received?.Name);
        Assert.Equal(target.TwoLetterISOLanguageName, sut.GetCultureName());
    }

    [Fact]
    public void ChangeCulture_SameCulture_DoesNotRaiseEvent()
    {
        var sut = new CultureStateService();
        var raised = false;
        sut.CultureChanged += (_, _) => raised = true;

        sut.ChangeCulture(sut.CurrentCulture);

        Assert.False(raised);
    }
}
