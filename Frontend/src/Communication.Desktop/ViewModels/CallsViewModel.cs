using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Communication.Desktop.ViewModels;

public sealed partial class CallsViewModel : ViewModelBase
{
    [ObservableProperty] private string callCode = "";
    [ObservableProperty] private string message = "";

    [RelayCommand]
    private void CreateCall() => Message = "A criação de chamadas estará disponível em breve.";

    [RelayCommand]
    private void JoinCall()
    {
        Message = string.IsNullOrWhiteSpace(CallCode)
            ? "Digite o código da chamada para continuar."
            : "A entrada em chamadas estará disponível em breve.";
    }
}
