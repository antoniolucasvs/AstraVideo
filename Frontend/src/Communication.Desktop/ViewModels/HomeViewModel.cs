using System.Net.Http;
using System.Threading.Tasks;
using Communication.Desktop.Services.Api;
using Communication.Desktop.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Communication.Desktop.ViewModels;

public sealed partial class HomeViewModel(SessionService session, NavigationService navigation, ApiClient api) : ViewModelBase
{
    public string Greeting => $"Olá, {session.Current?.User.DisplayName}!";
    [ObservableProperty] private string message = "";

    [RelayCommand]
    private async Task LogoutAsync()
    {
        try
        {
            await session.LogoutAsync();
            navigation.NavigateTo(new AuthViewModel(api, session, navigation));
        }
        catch (ApiException exception) { Message = exception.Message; }
        catch (HttpRequestException) { Message = "Não foi possível conectar ao servidor para sair. Tente novamente."; }
        catch (TaskCanceledException) { Message = "O servidor demorou para responder. Tente novamente."; }
    }
}
