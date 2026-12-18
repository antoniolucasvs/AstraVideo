using System.Collections.Generic;
using System.Linq;

namespace Communication.Desktop.ViewModels;

public sealed record FriendViewModel(string Name, string Initials, string Status, string StatusColor);

public sealed class FriendsViewModel(bool isDevelopment) : ViewModelBase
{
    public IReadOnlyList<FriendViewModel> Friends { get; } = isDevelopment
        ? [new("Marina", "MA", "Online", "#69B58B"), new("Pedro", "PE", "Em chamada", "#8C9FE0"), new("Julia", "JU", "Online", "#69B58B"), new("Rafael", "RA", "Offline", "#92959E")]
        : [];
    public string Summary => $"{Friends.Count(f => f.Status != "Offline")} online";
    public bool IsEmpty => Friends.Count == 0;
    public bool IsPreview => isDevelopment;
}
