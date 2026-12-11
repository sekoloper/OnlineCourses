using System.Net.Http.Headers;

namespace SubmissionService.Notifications;

public interface INotificationClient
{
    // true, если Сервис уведомлений принял уведомление. Сбой не должен ломать основную операцию
    Task<bool> SendAsync(Guid userId, string type, Guid? relatedEntityId, string text, string accessToken);
}

public class NotificationClient : INotificationClient
{
    private readonly HttpClient _http;
    private readonly ILogger<NotificationClient> _logger;

    public NotificationClient(HttpClient http, ILogger<NotificationClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<bool> SendAsync(Guid userId, string type, Guid? relatedEntityId, string text, string accessToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "api/notifications")
            {
                Content = JsonContent.Create(new { userId, type, relatedEntityId, text })
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            using var response = await _http.SendAsync(request);
            if (response.IsSuccessStatusCode)
                return true;

            _logger.LogWarning("Сервис уведомлений отклонил уведомление: {StatusCode}", response.StatusCode);
            return false;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "Сервис уведомлений недоступен, уведомление не отправлено");
            return false;
        }
    }
}
