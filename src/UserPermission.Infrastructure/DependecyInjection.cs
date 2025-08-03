using Dsr.Architecture.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UserPermission.Domain.Interfaces.Infrastructure.Repositories;
using UserPermission.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using UserPermission.Domain.Interfaces.Infrastructure;
using UserPermission.Domain.Interfaces.Infrastructure.Messaging;
using UserPermission.Infrastructure.Messaging;

namespace UserPermission.Infrastructure;

/// <summary>
/// Provides extension methods for dependency injection in the Infrastructure layer.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds infrastructure-specific services to the service collection.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the services to.</param>
    /// <param name="configuration">The <see cref="IConfiguration"/> for retrieving settings.</param>
    /// <returns>The <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPersistenceServices(configuration);
        var persistenceSettings = services.BuildServiceProvider().GetRequiredService<IPersistenceSettings>();
        
        return services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(persistenceSettings.ConnectionString)
            )
            .AddScoped<IUnitOfWork, UnitOfWork>()
            .AddScoped<IPermissionRepository, PermissionRepository>()
            .AddScoped<IPermissionTypeRepository, PermissionTypeRepository>()
            .AddScoped<IElasticsearchRepository, ElasticsearchRepository>()
            .AddScoped<IKafkaProducerService, KafkaProducerService>();
    }
}
