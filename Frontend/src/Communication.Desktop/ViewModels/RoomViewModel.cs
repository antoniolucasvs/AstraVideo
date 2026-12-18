using System;
using System.Collections.Generic;
using Communication.Desktop.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Communication.Desktop.ViewModels;

public sealed record ParticipantViewModel(string Name, string Initials, bool IsSelf);

public sealed partial class RoomViewModel : ViewModelBase
{
    private readonly HomeViewModel home;
    private readonly NavigationService navigation;
    public string Code { get; } = $"DEMO-{Random.Shared.Next(100000, 1000000)}";
    public IReadOnlyList<ParticipantViewModel> Participants { get; }
    public string ParticipantCount => $"{Participants.Count} de 6 participantes";
    [ObservableProperty] private string message = "";

    public RoomViewModel(HomeViewModel home, NavigationService navigation)
    {
        this.home = home;
        this.navigation = navigation;
        Participants = [new(home.DisplayName, home.Initials, true)];
    }

    [RelayCommand]
    private void LeaveRoom() => navigation.NavigateTo(home);

    [RelayCommand]
    private void PreviewMicrophone() => Message = "O microfone ainda não está disponível nesta prévia.";
    [RelayCommand]
    private void PreviewCamera() => Message = "A câmera ainda não está disponível nesta prévia.";
    [RelayCommand]
    private void PreviewScreen() => Message = "O compartilhamento de tela ainda não está disponível nesta prévia.";
}
