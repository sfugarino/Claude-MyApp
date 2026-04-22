using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Users.Create;

public class CreateUserCommand
{
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}