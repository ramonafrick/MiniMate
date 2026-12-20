// Tests for ProfileStateService — covers: update, notification, clear.
using MiniMate.Modules.Profile.Application.Models;
using MiniMate.Modules.Profile.Application.Services;

namespace MiniMate.Profile.Tests;

public class ProfileStateServiceTests
{
    [Fact]
    public void UpdateProfile_StoresProfileAndRaisesEvent()
    {
        var sut = new ProfileStateService();
        UserProfile? received = null;
        sut.ProfileStateChanged += (_, p) => received = p;
        var profile = new UserProfile { Name = "Mia" };

        sut.UpdateProfile(profile);

        Assert.Same(profile, sut.CurrentProfile);
        Assert.Same(profile, received);
    }

    [Fact]
    public void ClearProfile_RemovesCachedProfile()
    {
        var sut = new ProfileStateService();
        sut.UpdateProfile(new UserProfile { Name = "Mia" });

        sut.ClearProfile();

        Assert.Null(sut.CurrentProfile);
    }

    [Fact]
    public void NewUserProfile_HasGermanAsDefaultLanguage()
    {
        Assert.Equal("de", new UserProfile().Language);
    }
}
