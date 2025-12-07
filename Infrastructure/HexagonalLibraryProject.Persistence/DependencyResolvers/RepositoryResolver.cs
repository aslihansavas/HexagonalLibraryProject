using Microsoft.Extensions.DependencyInjection;
using HexagonalLibraryProject.Domain.SecondaryPorts;
using HexagonalLibraryProject.Persistence.EFRepositories;

namespace HexagonalLibraryProject.Persistence.DependencyResolvers;

public static class RepositoryResolver
{
    public static IServiceCollection AddRepositoryService(this IServiceCollection services)
    {
        services.AddScoped<IAuthorRepository, AuthorRepository>();
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<IBookTagRepository, BookTagRepository>();

        return services;
    }
}

