using Microsoft.EntityFrameworkCore;  
using UserPermission.Domain.Entities; 

namespace UserPermission.Infrastructure;

/// <summary>
/// Represents the application database context, responsible for managing entity configurations and database sessions.
/// </summary>
/// <param name="options">The options for this context.</param>
public partial class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Applies entity configurations from the containing assembly.
    /// </summary>
    /// <param name="modelBuilder">The builder being used to construct the model for this context.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Permission>(b =>
        {
            b.HasKey(p => p.Id);
            b.Property(p => p.Id).ValueGeneratedOnAdd();
            b.Property(p => p.EmployeeForename).IsRequired();
            b.Property(p => p.EmployeeSurname).IsRequired();
            b.Property(p => p.PermissionDate).IsRequired();
            b.Property(p => p.PermissionType).IsRequired();
            b.HasOne(p => p.PermissionTypeObject)
                .WithMany()
                .HasForeignKey(i => i.PermissionType)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<PermissionType>(b =>
        {
            b.HasKey(pt => pt.Id);
            b.Property(pt => pt.Id).ValueGeneratedOnAdd();
            b.Property(pt => pt.Description).HasMaxLength(500);
        });
        modelBuilder.Seed();
    }
}     