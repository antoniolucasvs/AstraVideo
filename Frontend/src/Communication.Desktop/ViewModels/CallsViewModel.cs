using System.Threading.Tasks;
using Communication.Desktop.Services.Api;
using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Communication.Desktop.ViewModels;

public sealed partial class CallsViewModel(Func<Task>? createRoom = null) : ViewModelBase
{
    [ObservableProperty] private string callCode = "";
    [ObservableProperty] private string message = "";

    [ObservableProperty] private bool isBusy;
    public bool IsIdle => !IsBusy;
    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(IsIdle));

    [RelayCommand]
    private async Task CreateCallAsync()
    {
        IsBusy = true;
        Message = "";
        try { if (createRoom is not null) await createRoom(); }
        catch (ApiException exception) { Message = exception.Message; }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private void JoinCall()
    {
        Message = string.IsNullOrWhiteSpace(CallCode)
            ? "Digite o código da chamada para continuar."
            : "A entrada em chamadas estará disponível em breve.";
    }
}


