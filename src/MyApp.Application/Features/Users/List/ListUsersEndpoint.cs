namespace MyApp.Application.Features.Users.List;

public record ListUsersEndpoint
{
    public record ListUsersDto(
        Guid Id,
        string Email,
        string FirstName,
        string LastName,
        bool IsActive,
        DateTime CreatedAt
    );
}