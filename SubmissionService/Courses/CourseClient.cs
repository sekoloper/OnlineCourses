using System.Net;
using System.Net.Http.Headers;

namespace SubmissionService.Courses;

public record AssignmentInfo(Guid Id, string Title, string Description, DateOnly Deadline);

public record CourseInfo(Guid Id, Guid? TeacherId);

public record ApiResult<T>(HttpStatusCode StatusCode, T? Value);

public interface ICourseClient
{
    Task<ApiResult<List<AssignmentInfo>>> GetAssignmentsAsync(Guid courseId, string accessToken);

    Task<ApiResult<CourseInfo>> GetCourseAsync(Guid courseId, string accessToken);

    Task<bool> RegisterResultAsync(Guid courseId, Guid studentId, Guid assignmentId, decimal grade, string accessToken);
}

public class CourseClient : ICourseClient
{
    private readonly HttpClient _http;
    private readonly ILogger<CourseClient> _logger;

    public CourseClient(HttpClient http, ILogger<CourseClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public Task<ApiResult<List<AssignmentInfo>>> GetAssignmentsAsync(Guid courseId, string accessToken) =>
        GetAsync<List<AssignmentInfo>>($"api/courses/{courseId}/assignments", accessToken);

    public Task<ApiResult<CourseInfo>> GetCourseAsync(Guid courseId, string accessToken) =>
        GetAsync<CourseInfo>($"api/courses/{courseId}", accessToken);

    public async Task<bool> RegisterResultAsync(
        Guid courseId, Guid studentId, Guid assignmentId, decimal grade, string accessToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "api/results")
            {
                Content = JsonContent.Create(new { courseId, studentId, assignmentId, grade })
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            using var response = await _http.SendAsync(request);
            if (response.IsSuccessStatusCode)
                return true;

            _logger.LogWarning("Сервис курса не принял результат работы: {StatusCode}", response.StatusCode);
            return false;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "Сервис курса недоступен, результат работы не передан");
            return false;
        }
    }

    private async Task<ApiResult<T>> GetAsync<T>(string url, string accessToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            using var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                return new ApiResult<T>(response.StatusCode, default);

            var value = await response.Content.ReadFromJsonAsync<T>();
            return new ApiResult<T>(HttpStatusCode.OK, value);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return new ApiResult<T>(HttpStatusCode.ServiceUnavailable, default);
        }
    }
}
