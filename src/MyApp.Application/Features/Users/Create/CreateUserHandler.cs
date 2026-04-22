using MyApp.Application.Common;
using MyApp.Application.Features.Users.Create;
using MyApp.Domain.Entities;
using MyApp.Domain.Interfaces;

namespace MyApp.Application.Features.Users.Create;

public class CreateUserHandler
{
    private readonly IRepository<User> _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserHandler(IRepository<User> userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<object>> Handle(CreateUserCommand command, CancellationToken cancellationToken = default)
    {
        var existingUser = await _userRepository.GetAllAsync();
        if (existingUser.Any(u => u.Email == command.Email))
        {
            return Result<object>.Failure("A user with this email already exists");
        }

        var user = new User(command.Email, command.FirstName, command.LastName);
        await _userRepository.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return Result<object>.Success(new { user.Id }, "User created successfully");
    }
}