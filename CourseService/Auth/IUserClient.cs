namespace CourseService.Auth;


public interface IUserClient
{
    Task<UserInfo?> GetUserAsync(Guid id);
}