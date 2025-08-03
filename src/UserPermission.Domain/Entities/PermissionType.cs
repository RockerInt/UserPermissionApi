using Dsr.Architecture.Domain.Entities;

namespace UserPermission.Domain.Entities;

/// <summary>
/// Represents a permission type in the service.
/// </summary>
public class PermissionType() : Entity<int>(default) 
{
    /// <summary>
    /// Gets or sets the description of the permission type.
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Initializes a new instance of the <see cref="PermissionType"/> class with default values.
    /// </summary>
    /// <param name="description">The description of the permission type.</param>
    public PermissionType(string description) : this()
        => Description = description;

}