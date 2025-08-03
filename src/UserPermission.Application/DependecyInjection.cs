using Dsr.Architecture.Application;
using Microsoft.Extensions.DependencyInjection;
using UserPermission.Domain.Entities;

namespace UserPermission.Application;

/// <summary>
/// Provides extension methods for dependency injection in the Application layer.
/// </summary>
public static class DependecyInjection
{
    /// <summary>
    /// Adds application-specific services to the service collection.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the services to.</param>
    /// <returns>The <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
        => services.AddApplicationServices()
                   .AddMediatR(cf => cf.RegisterServicesFromAssembly(typeof(Permission).Assembly))
                   .AddMediatR(cf => cf.RegisterServicesFromAssembly(typeof(DependecyInjection).Assembly));
}
