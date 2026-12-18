using System;
using System.Threading.Tasks;
using Communication.Contracts.Requests;
using Communication.Desktop.Services.Api;
using Communication.Desktop.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Communication.Desktop.ViewModels;

public sealed partial class AuthViewModel(ApiClient api, SessionService session, NavigationService navigation) : ViewModelBase
{
    [ObservableProperty] private int selectedTab;
    [ObservableProperty] private string loginEmail = "";
    [ObservableProperty] private string loginPassword = "";
    [ObservableProperty] private string displayName = "";
    [ObservableProperty] private string registrationEmail = "";
    [ObservableProperty] private string registrationPassword = "";
    [ObservableProperty] private string message = "";
    [ObservableProperty] private bool isBusy;
    public bool IsIdle => !IsBusy;
    private bool CanSubmit() => !IsBusy;

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(IsIdle));
        LoginCommand.NotifyCanExecuteChanged();
        RegisterCommand.NotifyCanExecuteChanged();
    }

    partial void OnSelectedTabChanged(int value)
    {
        LoginPassword = "";
        RegistrationPassword = "";
        Message = "";
    }

    [RelayCommand(CanExecute = nameof(CanSubmit))]
    private async Task LoginAsync()
    {
        Message = "";
        if (string.IsNullOrWhiteSpace(LoginEmail) || string.IsNullOrEmpty(LoginPassword))
        { Message = "Preencha o e-mail e a senha."; return; }
        IsBusy = true;
        try
        {
            var response = await api.LoginAsync(new LoginRequest(LoginEmail, LoginPassword));
            session.Start(response);
            LoginPassword = "";
            navigation.NavigateTo(new HomeViewModel(session, navigation, api));
        }
        catch (ApiException exception) { Message = exception.Message; }
        finally { IsBusy = false; }
    }

    [RelayCommand(CanExecute = nameof(CanSubmit))]
    private async Task RegisterAsync()
    {
        Message = "";
        IsBusy = true;
        try
        {
            var user = await api.RegisterAsync(new RegisterRequest(DisplayName, RegistrationEmail, RegistrationPassword));
            LoginEmail = user.Email;
            SelectedTab = 0;
            RegistrationPassword = "";
            Message = "Conta criada! Entre com seu e-mail e senha.";
        }
        catch (ApiException exception) { Message = exception.Message; }
        finally { IsBusy = false; }
    }
}
