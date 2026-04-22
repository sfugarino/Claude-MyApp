using FluentAssertions;
using FastEndpoints;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using MyApp.Application.Features.Users.Create;
using MyApp.Application.Features.Users.List;
using System.Net;
using Xunit;

namespace MyApp.IntegrationTests.Users;

public class UsersEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public UsersEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task POST_CreateUser_ShouldReturn201()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/users", new
        {
            Email = "test@example.com",
            FirstName = "John",
            LastName = "Doe"
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task POST_CreateUser_ShouldReturnBadRequestForInvalidEmail()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/users", new
        {
            Email = "invalid-email",
            FirstName = "John",
            LastName = "Doe"
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GET_ListUsers_ShouldReturn200()
    {
        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GET_ListUsers_ShouldReturnEmptyListWhenNoUsers()
    {
        // Act
        var response = await _client.GetAsync("/api/users?page=1&pageSize=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("\"Items\":[]");
    }
}