using System.Net.Http;

namespace Communication.Desktop.Services.Api;

public sealed class ApiClient(HttpClient httpClient)
{
    public HttpClient HttpClient { get; } = httpClient;
}
