using Communication.Desktop.Services.Navigation;
using CommunityToolkit.Mvvm.Input;

namespace Communication.Desktop.ViewModels;

public sealed partial class MainViewModel : ViewModelBase
{
    public NavigationService Navigation { get; }

    public MainViewModel(NavigationService navigation)
    {
        Navigation = navigation;
        ShowAuth();
    }

    [RelayCommand]
    private void ShowAuth() => Navigation.NavigateTo(new AuthViewModel());

    [RelayCommand]
    private void ShowAbout() => Navigation.NavigateTo(new AboutViewModel());
}
