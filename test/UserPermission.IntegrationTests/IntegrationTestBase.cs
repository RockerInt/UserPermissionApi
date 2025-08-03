using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using UserPermission.Api;
using UserPermission.Infrastructure;
using System.IO;

namespace UserPermission.IntegrationTests;

/// <summary>
/// Base class for integration tests, providing a configured web application factory and HTTP client.
/// </nunit>
public class IntegrationTestBase
{
    /// <summary>
    /// The HTTP client used to make requests to the test server.
    /// </summary>
    protected HttpClient _client;
    /// <summary>
    /// The web application factory used to create and configure the test server.
    /// </summary>
    protected WebApplicationFactory<Program> _factory;
    /// <summary>
    /// The path to the temporary SQLite database file.
    /// </summary>
    private string _dbPath;

    /// <summary>
    /// Sets up the test environment before each test.
    /// Configures an in-memory SQLite database and applies migrations.
    /// </summary>
    [SetUp]
    public void Setup()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".db");

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove the existing AppDbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add AppDbContext using a file-based SQLite database
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseSqlite($"DataSource={_dbPath}");
                });

                // Build the service provider
                var sp = services.BuildServiceProvider();

                // Create a scope to obtain a reference to the database contexts
                using var scope = sp.CreateScope();
                var scopedServices = scope.ServiceProvider;
                var dbContext = scopedServices.GetRequiredService<AppDbContext>();

                // Apply migrations
                dbContext.Database.Migrate();
            });
        });
        _client = _factory.CreateClient();
    }

    /// <summary>
    /// Tears down the test environment after each test.
    /// Disposes the HTTP client and web application factory, and deletes the temporary database file.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();

        // Delete the temporary database file
        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }
    }
}
