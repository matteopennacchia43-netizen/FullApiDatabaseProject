using System.Net.Http.Headers;
using System.Net.Http.Json;
using FullApiDatabaseProject.Shared.Models;
using FullApiDatabaseProject.Shared.Models.Auth;
using FullApiDatabaseProject.Shared.Models.Fatture;

namespace FullApiDatabaseProject.MauiBlazor.Services;

public sealed class ApiClient(HttpClient http, SessionState session)
{
    public async Task<string?> LoginAsync(LoginRequest request)
    {
        HttpResponseMessage response = await http.PostAsJsonAsync("api/auth/login", request);
        ApiResponse<AuthResponse>? result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>();

        if (!response.IsSuccessStatusCode || result?.Data is null)
            return result?.Message ?? "Login non riuscito.";

        session.SetSession(result.Data.Token, result.Data.Username, result.Data.Ruolo);
        return null;
    }

    public async Task<IReadOnlyList<FatturaDto>> GetFattureAsync()
    {
        using HttpRequestMessage request = Secured(HttpMethod.Get, "api/fatture");
        HttpResponseMessage response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        ApiResponse<List<FatturaDto>>? result = await response.Content.ReadFromJsonAsync<ApiResponse<List<FatturaDto>>>();
        return result?.Data ?? [];
    }

    public async Task<string?> CreateFatturaAsync(CreateFatturaRequest model)
    {
        using HttpRequestMessage request = Secured(HttpMethod.Post, "api/fatture");
        request.Content = JsonContent.Create(model);
        HttpResponseMessage response = await http.SendAsync(request);
        if (response.IsSuccessStatusCode) return null;

        ApiResponse<FatturaDto>? error = await response.Content.ReadFromJsonAsync<ApiResponse<FatturaDto>>();
        return error?.Message ?? "Impossibile creare la fattura.";
    }

    public async Task DeleteFatturaAsync(int id)
    {
        using HttpRequestMessage request = Secured(HttpMethod.Delete, $"api/fatture/{id}");
        HttpResponseMessage response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }

    private HttpRequestMessage Secured(HttpMethod method, string uri)
    {
        HttpRequestMessage request = new(method, uri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", session.Token);
        return request;
    }
}
