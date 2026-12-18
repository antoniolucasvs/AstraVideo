using Communication.Desktop.Services.Capture;
using System.Linq;
using System.Threading.Tasks;
using Communication.Contracts.Responses;
using Communication.Desktop.Services.Api;
using System;
using System.Collections.Generic;
using Communication.Desktop.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Communication.Desktop.ViewModels;

public sealed record ParticipantViewModel(string Name, string Initials, bool IsSelf);

public sealed partial class RoomViewModel : ViewModelBase
{
    public ScreenPreview Screen { get; } = new();
    private readonly HomeViewModel home;
    private readonly NavigationService navigation;
    private readonly RoomResponse? room;
    private readonly ApiClient? api;
    private readonly SessionService? session;
    public bool IsPreview => room is null;
    public string Code { get; } = $"DEMO-{Random.Shared.Next(100000, 1000000)}";
    public IReadOnlyList<ParticipantViewModel> Participants { get; }
    public string ParticipantCount => $"{Participants.Count} de 6 participantes";
    [ObservableProperty] private string message = "";

    public RoomViewModel(HomeViewModel home, NavigationService navigation, RoomResponse? room = null, ApiClient? api = null, SessionService? session = null)
    {
        this.room = room;
        this.api = api;
        this.session = session;
        if (room is not null) Code = room.Code;
        this.home = home;
        this.navigation = navigation;
        Participants = room is null ? [new(home.DisplayName, home.Initials, true)]
            : room.Participants.Select(p => new ParticipantViewModel(p.DisplayName,
                string.Concat(p.DisplayName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(n => char.ToUpperInvariant(n[0]))),
                p.UserId == session?.Current?.User.Id)).ToArray();
    }

    [RelayCommand]
    private async Task LeaveRoomAsync()
    {
        try
        {
            if (room is not null && api is not null && session is not null)
                await api.LeaveRoomAsync(room.Id, await session.GetAccessTokenAsync());
            await Screen.DisposeAsync();
            navigation.NavigateTo(home);
        }
        catch (ApiException exception) { Message = exception.Message; }
    }

    [RelayCommand]
    private void PreviewMicrophone() => Message = "O microfone ainda não está disponível nesta prévia.";
    [RelayCommand]
    private void PreviewCamera() => Message = "A câmera ainda não está disponível nesta prévia.";
    [RelayCommand]
    private async Task PreviewScreenAsync(nint owner) => await Screen.ToggleAsync(owner);
}


