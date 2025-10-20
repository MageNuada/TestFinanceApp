using CurrencyService.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository;
using Repository.Models;
using System.Security.Claims;

namespace CurrencyApp.Tests;

[TestClass]
public sealed class CurrencyControllerTests
{
    private CurrencyController _controller;
    private RepositoryDbContext _context;

    public TestContext TestContext { get; set; }

    [TestInitialize]
    public void TestInitialize()
    {
        var options = new DbContextOptionsBuilder<RepositoryDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new RepositoryDbContext(options);
        _controller = new CurrencyController(_context);

        InitData();
    }

    private void InitData()
    {
        var currencies = new List<Currency>
        {
            new() { Id = 1, Name = "US Dollar", Rate = 91.5 },
            new() { Id = 2, Name = "Euro", Rate = 99.2 },
            new() { Id = 3, Name = "British Pound", Rate = 115.7 },
            new() { Id = 4, Name = "Japanese Yen",  Rate = 0.62 }
        };

        _context.Currencies.AddRange(currencies);

        var user = new User
        {
            Id = 1,
            Name = "testuser",
            Password = "password123",
            FavoriteCurrencies = [currencies[0], currencies[1]]
        };

        _context.Users.Add(user);
        _context.SaveChanges();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _context?.Dispose();
    }

    [TestMethod]
    public async Task GetFavoriteCurrencies_WithValidUser_ReturnsFavoriteCurrencies()
    {
        var user = CreateTestUser(1, "testuser");
        SetupControllerContext(user);

        var result = await _controller.GetFavoriteCurrencies(TestContext.CancellationToken);

        Assert.IsInstanceOfType<OkObjectResult>(result);
        var okResult = (OkObjectResult)result;
        var currencies = (List<Currency>)okResult.Value;

        Assert.HasCount(2, currencies);
        Assert.IsTrue(currencies.Any(c => c.Name == "US Dollar"));
        Assert.IsTrue(currencies.Any(c => c.Name == "Euro"));
        Assert.IsFalse(currencies.Any(c => c.Name == "British Pound"));
        Assert.IsFalse(currencies.Any(c => c.Name == "Japanese Yen"));
    }

    [TestMethod]
    public async Task GetFavoriteCurrencies_WithNonExistentUser_ReturnsNotFound()
    {
        var user = CreateTestUser(999, "nonexistent");
        SetupControllerContext(user);

        var result = await _controller.GetFavoriteCurrencies(CancellationToken.None);

        Assert.IsInstanceOfType<NotFoundObjectResult>(result);
    }

    [TestMethod]
    public async Task GetFavoriteCurrencies_WithoutAuthentication_ReturnsUnauthorized()
    {
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal() }
        };

        var result = await _controller.GetFavoriteCurrencies(CancellationToken.None);

        Assert.IsInstanceOfType<UnauthorizedObjectResult>(result);
    }

    private static ClaimsPrincipal CreateTestUser(int userId, string userName)
    {
        return new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, userName)
        ], "TestAuthentication"));
    }

    private void SetupControllerContext(ClaimsPrincipal user)
    {
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }
}
