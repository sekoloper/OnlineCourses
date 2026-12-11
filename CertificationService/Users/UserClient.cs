using System.Net;

namespace CertificationService.Users;

public record UserInfo(Guid Id, string Email, string DisplayName, string Role);

public record ApiResult<T>(HttpStatusCode StatusCode, T? Value);

public interface IUserClient
{
    // Получение имени пользователя для удостоверения
    Task<ApiResult<UserInfo>> GetUserAsync(Guid id);
}

public class UserClient : IUserClient
{
    private readonly HttpClient _http;

    public UserClient(HttpClient http) => _http = http;

    public async Task<ApiResult<UserInfo>> GetUserAsync(Guid id)
    {
        try
        {
            using var response = await _http.GetAsync($"api/users/{id}");
            if (!response.IsSuccessStatusCode)
                return new ApiResult<UserInfo>(response.StatusCode, null);

            var user = await response.Content.ReadFromJsonAsync<UserInfo>();
            return new ApiResult<UserInfo>(HttpStatusCode.OK, user);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return new ApiResult<UserInfo>(HttpStatusCode.ServiceUnavailable, null);
        }
    }
}
