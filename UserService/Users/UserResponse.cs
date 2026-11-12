namespace UserService.Users;

public record UserResponse(Guid Id, string Email, string DisplayName, string Role);