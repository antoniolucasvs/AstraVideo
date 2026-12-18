using System.Net;
using System.Net.Http.Json;
using Communication.Contracts.Responses;
using Communication.Desktop.Services.Api;
using Communication.Desktop.Services.Navigation;
using Communication.Desktop.ViewModels;

namespace Communication.Desktop.Tests;

public sealed class AuthenticationTests
{
    [Fact]
    public async Task Registration_returns_to_login_without_opening_a_session()
    {
        var user = new RegisterResponse("id", "Lucas", "test@example.com", DateTimeOffset.UtcNow);
        var api = Client(_ => new(HttpStatusCode.Created) { Content = JsonContent.Create(user) });
        var session = new SessionService(api);
        var vm = new AuthViewModel(api, session, new NavigationService())
        { SelectedTab = 1, DisplayName = "Lucas", RegistrationEmail = user.Email, RegistrationPassword = "long test password" };
        await vm.RegisterCommand.ExecuteAsync(null);
        Assert.Equal(0, vm.SelectedTab);
        Assert.Equal(user.Email, vm.LoginEmail);
        Assert.Empty(vm.RegistrationPassword);
        Assert.Null(session.Current);
        Assert.False(vm.IsBusy);
        Assert.Contains("Conta criada", vm.Message);
    }

    [Fact]
    public async Task Login_and_logout_update_session_and_navigation()
    {
        var result = new LoginResponse(new("id", "Lucas", "test@example.com", DateTimeOffset.UtcNow), "access", DateTimeOffset.UtcNow.AddMinutes(15), "refresh");
        var api = Client(request => request.RequestUri!.AbsolutePath.EndsWith("logout")
            ? new(HttpStatusCode.NoContent)
            : new(HttpStatusCode.OK) { Content = JsonContent.Create(result) });
        var session = new SessionService(api);
        var navigation = new NavigationService();
        var vm = new AuthViewModel(api, session, navigation) { LoginEmail = result.User.Email, LoginPassword = "test password" };
        await vm.LoginCommand.ExecuteAsync(null);
        Assert.NotNull(session.Current);
        Assert.Empty(vm.LoginPassword);
        var home = Assert.IsType<HomeViewModel>(navigation.CurrentViewModel);
        await home.LogoutCommand.ExecuteAsync(null);
        Assert.Null(session.Current);
        Assert.IsType<AuthViewModel>(navigation.CurrentViewModel);
    }

    [Theory]
    [InlineData(401)]
    [InlineData(429)]
    [InlineData(500)]
    public async Task Server_errors_are_shown_without_opening_a_session(int status)
    {
        var api = Client(_ => new((HttpStatusCode)status));
        var session = new SessionService(api);
        var navigation = new NavigationService();
        var vm = new AuthViewModel(api, session, navigation) { LoginEmail = "test@example.com", LoginPassword = "password" };
        await vm.LoginCommand.ExecuteAsync(null);
        Assert.False(string.IsNullOrWhiteSpace(vm.Message));
        Assert.False(vm.IsBusy);
        Assert.Null(session.Current);
        Assert.Null(navigation.CurrentViewModel);
    }

    [Fact]
    public async Task Network_errors_are_shown_and_form_is_reenabled()
    {
        var api = Client(_ => throw new HttpRequestException());
        var vm = new AuthViewModel(api, new SessionService(api), new NavigationService()) { LoginEmail = "test@example.com", LoginPassword = "password" };
        await vm.LoginCommand.ExecuteAsync(null);
        Assert.Contains("conectar", vm.Message);
        Assert.True(vm.IsIdle);
    }

    [Fact]
    public async Task Validation_errors_are_shown()
    {
        var api = Client(_ => new(HttpStatusCode.BadRequest)
        { Content = JsonContent.Create(new { errors = new { email = new[] { "E-mail inválido" } } }) });
        var vm = new AuthViewModel(api, new SessionService(api), new NavigationService());
        await vm.RegisterCommand.ExecuteAsync(null);
        Assert.Equal("E-mail inválido", vm.Message);
        Assert.True(vm.IsIdle);
    }

    private static ApiClient Client(Func<HttpRequestMessage, HttpResponseMessage> respond) =>
        new(new HttpClient(new Handler(respond)) { BaseAddress = new Uri("https://example.test/") });

    private sealed class Handler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(respond(request));
    }
}
