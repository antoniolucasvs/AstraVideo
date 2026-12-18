using Communication.Desktop.Services.Navigation;
using CommunityToolkit.Mvvm.Input;

namespace Communication.Desktop.ViewModels;

public sealed partial class MainViewModel : ViewModelBase
{
    public NavigationService Navigation { get; }

    public MainViewModel(NavigationService navigation)
    {
        Navigation = navigation;
        ShowWelcome();
    }

    [RelayCommand]
    private void ShowWelcome() => Navigation.NavigateTo(new WelcomeViewModel());

    [RelayCommand]
    private void ShowAbout() => Navigation.NavigateTo(new AboutViewModel());
}
