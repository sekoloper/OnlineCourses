using System.Net;

namespace CourseService.Auth;

public class UserClient : IUserClient
{
    private readonly HttpClient _http;
    public UserClient(HttpClient http) => _http = http;

    public async Task<UserInfo?> GetUserAsync(Guid id)
    {
        var response = await _http.GetAsync($"api/users/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserInfo>();
    }
}