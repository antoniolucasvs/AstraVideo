using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Communication.Desktop.Services.Api;
using Communication.Desktop.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Communication.Desktop.ViewModels;

public sealed partial class HomeViewModel(SessionService session, NavigationService navigation, ApiClient api, bool isDevelopment = false) : ViewModelBase
{
    private CallsViewModel? calls;
    public CallsViewModel Calls => calls ??= new(async () =>
    {
        if (isDevelopment)
        {
            navigation.NavigateTo(new RoomViewModel(this, navigation));
            return;
        }
        var room = await api.CreateRoomAsync(await session.GetAccessTokenAsync());
        navigation.NavigateTo(new RoomViewModel(this, navigation, room, api, session));
    });
    public FriendsViewModel Friends { get; } = new(isDevelopment);
    public string DisplayName => isDevelopment ? "Perfil Dev" : session.Current?.User.DisplayName ?? "Usuário";
    public string Initials => string.Concat(DisplayName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(part => char.ToUpperInvariant(part[0])));
    public string ProfileDescription => isDevelopment ? "Perfil de desenvolvimento" : session.Current?.User.Email ?? "";
    [ObservableProperty] private string panelTitle = "";
    [ObservableProperty] private string panelDescription = "";
    [ObservableProperty] private bool isPanelOpen;
    [ObservableProperty] private bool isProfilePanel;

    [RelayCommand]
    private void OpenProfile() => OpenPanel("Perfil", $"{DisplayName}\n{ProfileDescription}", true);
    [RelayCommand]
    private void OpenSettings() => OpenPanel("Configurações", "As preferências do aplicativo estarão disponíveis aqui.");
    [RelayCommand]
    private void AddFriend() => OpenPanel("Adicionar amigo", "Em breve você poderá encontrar e adicionar seus amigos aqui.");
    [RelayCommand]
    private void ClosePanel() => IsPanelOpen = false;

    private void OpenPanel(string title, string description, bool profile = false)
    {
        Message = "";
        PanelTitle = title;
        PanelDescription = description;
        IsProfilePanel = profile;
        IsPanelOpen = true;
    }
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




