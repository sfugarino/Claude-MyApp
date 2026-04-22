namespace MyApp.Application.Features.Users.Create;

public record CreateUserEndpoint
{
    public record CreateUserResponse(bool Success, string Message, Guid? UserId);
}