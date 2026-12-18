using Communication.Desktop.Services.Api;
using Communication.Desktop.Services.Navigation;
using CommunityToolkit.Mvvm.Input;

namespace Communication.Desktop.ViewModels;

public sealed partial class MainViewModel : ViewModelBase
{
    private readonly AuthViewModel auth;
    public NavigationService Navigation { get; }

    public MainViewModel(NavigationService navigation, AuthViewModel auth, SessionService session, ApiClient api, bool isDevelopment = false)
    {
        this.auth = auth;
        Navigation = navigation;
        if (isDevelopment)
            Navigation.NavigateTo(new HomeViewModel(session, navigation, api, isDevelopment: true));
        else
            ShowAuth();
    }

    [RelayCommand]
    private void ShowAuth() => Navigation.NavigateTo(auth);

    [RelayCommand]
    private void ShowAbout() => Navigation.NavigateTo(new AboutViewModel());
}


