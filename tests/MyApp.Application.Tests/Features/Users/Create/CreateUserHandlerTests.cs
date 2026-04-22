using FluentAssertions;
using MyApp.Application.Common;
using MyApp.Application.Features.Users.Create;
using MyApp.Domain.Entities;
using MyApp.Domain.Interfaces;
using Moq;

namespace MyApp.Application.Tests.Features.Users.Create;

public class CreateUserHandlerTests
{
    [Fact]
    public async Task Handle_WhenEmailExists_ShouldReturnFailure()
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = "existing@example.com",
            FirstName = "John",
            LastName = "Doe"
        };

        var existingUser = new User("existing@example.com", "Jane", "Smith");

        var repositoryMock = new Mock<IRepository<User>>();
        repositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<User> { existingUser });

        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var handler = new CreateUserHandler(repositoryMock.Object, unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(command);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("already exists");
    }

    [Fact]
    public async Task Handle_WhenValid_ShouldReturnSuccessWithId()
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = "newuser@example.com",
            FirstName = "John",
            LastName = "Doe"
        };

        var repositoryMock = new Mock<IRepository<User>>();
        repositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<User>());

        repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        var unitOfWorkMock = new Mock<IUnitOfWork>();
        unitOfWorkMock
            .Setup(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new CreateUserHandler(repositoryMock.Object, unitOfWorkMock.Object);

        // Act
        var result = await handler.Handle(command);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeEmpty(Guid.Empty);
    }
}