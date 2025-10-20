
using CommonModels.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Repository;
using Repository.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TemplateService.Models;

namespace UserService.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController(RepositoryDbContext dbContext, IConfiguration configuration) : ControllerBase
{
    [HttpPost("create")]
    public async Task<ActionResult> Create(UserDataDto request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Name == request.Name, cancellationToken);
        if (user == null)
        {
            user = new() { Name = request.Name, Password = request.Password };
            foreach(var curr in request.FavoriteCurrencies)
            {
                var foundCurrency = await dbContext.Currencies.FirstOrDefaultAsync(x => x.Name == curr, cancellationToken: cancellationToken);
                if (foundCurrency == null) continue;
                user.FavoriteCurrencies.Add(foundCurrency);
            }
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync(cancellationToken);
            return Ok();
        }
        return Conflict($"User {request.Name} already exists.");
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginRequestDto request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Name == request.Username && u.Password == request.Password, cancellationToken);

        if (user == null)
            return Unauthorized("Неверные учетные данные");

        var token = GenerateJwtToken(user);

        return new AuthResponseDto { Token = token, Expires = DateTime.Now.AddHours(1) };
    }

    [Authorize()]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        //выход на клиенте делаем на сайте
        return Ok();
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name)
        };

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
