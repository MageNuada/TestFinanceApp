namespace TemplateService.Models;

public class UserDataDto
{
    public string Name { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public List<string> FavoriteCurrencies { get; set; } = [];
}
