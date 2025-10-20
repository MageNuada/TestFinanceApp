using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Repository;
using TemplateService.Models;
using UserService.Controllers;

namespace CurrencyApp.Tests;

[TestClass]
public sealed class UserControllerTests
{
    private UserController _controller;
    private RepositoryDbContext _context;

    public TestContext TestContext { get; set; }

    [TestInitialize]
    public void TestInitialize()
    {
        // Настройка перед каждым тестом
        var options = new DbContextOptionsBuilder<RepositoryDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .AddInMemoryCollection(
            [
                new KeyValuePair<string, string>("ExpireHours", "1"),
                new KeyValuePair<string, string>("Jwt:Key", "12345678901234561234567890123456"),
                new KeyValuePair<string, string>("Jwt:Issuer", "CurrencyApp"),
                new KeyValuePair<string, string>("Jwt:Audience", "CurrencyAppUsers")
            ])
            .Build();

        _context = new RepositoryDbContext(options);
        _controller = new UserController(_context, configuration);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _context?.Dispose();
    }

    [TestMethod]
    public async Task CreateUser_WithValidData_ReturnsCreatedUser()
    {

        UserDataDto createUserRequest = new()
        {
            Name = "newuser",
            Password = "password123",
        };

        var result = await _controller.Create(createUserRequest, TestContext.CancellationToken);

        var createdUser = _context.Users.FirstOrDefault(x => x.Name == createUserRequest.Name && x.Password == createUserRequest.Password);
        Assert.IsNotNull(createdUser);
    }

    [TestMethod]
    public async Task CreateUser_WithDuplicateUsername_ReturnsBadRequest()
    {
        // Arrange
        var existingUser = new Repository.Models.User { Name = "existinguser", Password = "pass" };
        _context.Users.Add(existingUser);
        await _context.SaveChangesAsync(TestContext.CancellationToken);

        var createUserRequest = new UserDataDto
        {
            Name = "existinguser",
            Password = "newpassword",
        };

        var result = await _controller.Create(createUserRequest, TestContext.CancellationToken);

        Assert.IsInstanceOfType<ConflictObjectResult>(result);
    }
}
