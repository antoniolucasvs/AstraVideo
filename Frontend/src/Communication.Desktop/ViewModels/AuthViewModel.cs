using CommunityToolkit.Mvvm.ComponentModel;

namespace Communication.Desktop.ViewModels;

public sealed partial class AuthViewModel : ViewModelBase
{
    [ObservableProperty] private int selectedTab;
    [ObservableProperty] private string loginEmail = "";
    [ObservableProperty] private string loginPassword = "";
    [ObservableProperty] private string displayName = "";
    [ObservableProperty] private string registrationEmail = "";
    [ObservableProperty] private string registrationPassword = "";

    partial void OnSelectedTabChanged(int value)
    {
        LoginPassword = "";
        RegistrationPassword = "";
    }
}
