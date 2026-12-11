using System.Net.Http.Headers;

namespace CourseService.Integration;

public interface ICertificationClient
{
    // true, если удостоверение выдано. Сбой не должен отменять завершение курса
    Task<bool> IssueAsync(Guid studentId, Guid courseId, string courseTitle, decimal finalGrade, string accessToken);
}

public class CertificationClient : ICertificationClient
{
    private readonly HttpClient _http;
    private readonly ILogger<CertificationClient> _logger;

    public CertificationClient(HttpClient http, ILogger<CertificationClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<bool> IssueAsync(
        Guid studentId, Guid courseId, string courseTitle, decimal finalGrade, string accessToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "api/certificates")
            {
                Content = JsonContent.Create(new { studentId, courseId, courseTitle, finalGrade })
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            using var response = await _http.SendAsync(request);
            if (response.IsSuccessStatusCode)
                return true;

            _logger.LogWarning("Сервис сертификации не выдал удостоверение: {StatusCode}", response.StatusCode);
            return false;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "Сервис сертификации недоступен, удостоверение не выдано");
            return false;
        }
    }
}
