using MVCApp.Models;

namespace MVCApp.Services;

public class IdentityServiceClient
{
    private readonly HttpClient _httpClient;

    public IdentityServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AuthResponse?> LoginAsync(
        LoginViewModel model)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "/api/auth/login",
            model);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content
            .ReadFromJsonAsync<AuthResponse>();
    }
}