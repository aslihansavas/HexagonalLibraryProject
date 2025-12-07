using HexagonalLibraryProject.Application.CQRS.Handlers.AuthorHandlers;
using Microsoft.Extensions.DependencyInjection;

namespace HexagonalLibraryProject.Application.DependencyResolvers;

public static class UseCaseResolver
{
    public static IServiceCollection AddUseCaseService(this IServiceCollection services)
    {
        // MediatR - tüm handler'ları otomatik kaydet
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateAuthorCommandHandler).Assembly));

        return services;
    }
}

