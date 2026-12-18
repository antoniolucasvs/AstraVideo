using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Communication.Contracts.Requests;
using Communication.Contracts.Responses;

namespace Communication.Desktop.Services.Api;

public sealed class ApiException(string message) : Exception(message);

public sealed class ApiClient(HttpClient httpClient)
{
    public Task<RegisterResponse> RegisterAsync(RegisterRequest request) => SendAsync<RegisterResponse>("api/auth/register", request);
    public Task<LoginResponse> LoginAsync(LoginRequest request) => SendAsync<LoginResponse>("api/auth/login", request);
    public Task<LoginResponse> RefreshAsync(string token) => SendAsync<LoginResponse>("api/auth/refresh", new RefreshRequest(token));

    public async Task LogoutAsync(LoginResponse session)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "api/auth/logout");
        request.Headers.Authorization = new("Bearer", session.AccessToken);
        request.Content = JsonContent.Create(new RefreshRequest(session.RefreshToken));
        using var response = await httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode) throw new ApiException("Não foi possível encerrar a sessão no servidor. Tente novamente.");
    }

    private async Task<T> SendAsync<T>(string path, object body)
    {
        try
        {
            using var response = await httpClient.PostAsJsonAsync(path, body);
            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == HttpStatusCode.Unauthorized) throw new ApiException("E-mail ou senha inválidos, ou conta temporariamente bloqueada.");
                if ((int)response.StatusCode == 429) throw new ApiException("Muitas tentativas. Aguarde um minuto e tente novamente.");
                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                    if (json.RootElement.TryGetProperty("errors", out var errors))
                        throw new ApiException(string.Join(Environment.NewLine, errors.EnumerateObject().SelectMany(p => p.Value.EnumerateArray().Select(v => v.GetString()))));
                }
                throw new ApiException("O servidor não conseguiu concluir a solicitação. Tente novamente.");
            }
            return await response.Content.ReadFromJsonAsync<T>() ?? throw new ApiException("Resposta inválida do servidor.");
        }
        catch (HttpRequestException) { throw new ApiException("Não foi possível conectar ao servidor. Verifique sua conexão."); }
        catch (TaskCanceledException) { throw new ApiException("O servidor demorou para responder. Tente novamente."); }
        catch (JsonException) { throw new ApiException("Resposta inválida do servidor."); }
    }
}
