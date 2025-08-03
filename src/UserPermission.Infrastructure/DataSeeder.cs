using Microsoft.EntityFrameworkCore;
using UserPermission.Domain.Entities;

namespace UserPermission.Infrastructure;

/// <summary>
/// Provides extension methods for seeding initial data into the database.
/// </summary>
public static class DataSeeder
{
    /// <summary>
    /// Seeds initial data for PermissionType and Permission entities into the database.
    /// </summary>
    /// <param name="modelBuilder">The <see cref="ModelBuilder"/> instance.</param>
    public static void Seed(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PermissionType>().HasData(
            new PermissionType("Vacations") { Id = 1, CreateDate = new DateTime(2025, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) }, 
            new PermissionType("Personal issue") { Id = 2, CreateDate = new DateTime(2025, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) }
        );

        modelBuilder.Entity<Permission>().HasData(
            new Permission("Albert Richards", "Albert R", 1, new DateTime(2025, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified)) { Id = 1, CreateDate = new DateTime(2025, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
            new Permission("Susan White", "Susan W", 2, new DateTime(2025, 7, 29, 0, 0, 0, 0, DateTimeKind.Unspecified)) { Id = 2, CreateDate = new DateTime(2025, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) }
        );
    }
}
