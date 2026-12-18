using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Communication.Desktop.ViewModels;

public sealed partial class CallsViewModel(Action? createRoom = null) : ViewModelBase
{
    [ObservableProperty] private string callCode = "";
    [ObservableProperty] private string message = "";

    [RelayCommand]
    private void CreateCall() => createRoom?.Invoke();

    [RelayCommand]
    private void JoinCall()
    {
        Message = string.IsNullOrWhiteSpace(CallCode)
            ? "Digite o código da chamada para continuar."
            : "A entrada em chamadas estará disponível em breve.";
    }
}

