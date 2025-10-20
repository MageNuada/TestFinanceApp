using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Repository;

public static class RegistrationExtensions
{
    public static void AddDb(this IServiceCollection services)
    {
        services.AddDbContext<RepositoryDbContext>(options => options.UseNpgsql("Host=localhost;Database=currency_app;Username=postgres;Password=password"));
    }
}
