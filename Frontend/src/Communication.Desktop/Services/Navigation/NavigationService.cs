using Communication.Desktop.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Communication.Desktop.Services.Navigation;

public sealed partial class NavigationService : ObservableObject
{
    [ObservableProperty]
    private ViewModelBase? currentViewModel;

    public void NavigateTo(ViewModelBase viewModel) => CurrentViewModel = viewModel;
}
