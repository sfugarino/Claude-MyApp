using FluentAssertions;
using MyApp.Domain.Entities;
using Xunit;

namespace MyApp.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void Create_User_ShouldSetCorrectProperties()
    {
        // Arrange
        var email = "test@example.com";
        var firstName = "John";
        var lastName = "Doe";

        // Act
        var user = new User(email, firstName, lastName);

        // Assert
        user.Email.Should().Be(email);
        user.FirstName.Should().Be(firstName);
        user.LastName.Should().Be(lastName);
        user.IsActive.Should().BeTrue();
        user.DeactivatedAt.Should().BeNull();
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        // Arrange
        var user = new User("test@example.com", "John", "Doe");

        // Act
        user.Deactivate();

        // Assert
        user.IsActive.Should().BeFalse();
        user.DeactivatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Activate_ShouldSetIsActiveToTrue()
    {
        // Arrange
        var user = new User("test@example.com", "John", "Doe");
        user.Deactivate();

        // Act
        user.Activate();

        // Assert
        user.IsActive.Should().BeTrue();
        user.DeactivatedAt.Should().BeNull();
    }

    [Fact]
    public void Activate_WhenAlreadyActive_ShouldNotChangeState()
    {
        // Arrange
        var user = new User("test@example.com", "John", "Doe");

        // Act
        user.Activate();

        // Assert
        user.IsActive.Should().BeTrue();
    }
}