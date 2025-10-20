using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository;
using System.Security.Claims;

namespace CurrencyService.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class CurrencyController(RepositoryDbContext dbContext) : ControllerBase
{
    [HttpGet("favorites")]
    public async Task<ActionResult> GetFavoriteCurrencies(CancellationToken cancellationToken)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
        {
            return Unauthorized("User ID not found in token");
        }

        var user = await dbContext.Users
            .Include(u => u.FavoriteCurrencies)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken: cancellationToken);

        if (user == null)
        {
            return NotFound("User not found");
        }

        return Ok(user.FavoriteCurrencies);
    }
}
