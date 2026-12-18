using Communication.Desktop.Services.Api;
using Communication.Desktop.Services.Navigation;
using Communication.Desktop.ViewModels;

namespace Communication.Desktop.Tests;

public sealed class StartupTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Development_bypasses_login_without_creating_session(bool development)
    {
        var api = new ApiClient(new HttpClient { BaseAddress = new Uri("https://example.test/") });
        var session = new SessionService(api);
        var navigation = new NavigationService();
        var auth = new AuthViewModel(api, session, navigation);
        _ = new MainViewModel(navigation, auth, session, api, development);
        Assert.Null(session.Current);
        if (development)
        {
            var home = Assert.IsType<HomeViewModel>(navigation.CurrentViewModel);
            Assert.Equal("Perfil Dev", home.DisplayName);
            Assert.Equal("PD", home.Initials);
        }
        else Assert.Same(auth, navigation.CurrentViewModel);
    }
}
