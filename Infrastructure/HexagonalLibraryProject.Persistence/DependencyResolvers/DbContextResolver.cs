using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using HexagonalLibraryProject.Persistence.EFData;

namespace HexagonalLibraryProject.Persistence.DependencyResolvers;

public static class DbContextResolver
{
    public static IServiceCollection AddDbContextService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<LibraryContext>(opt =>
            opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        return services;
    }
}

