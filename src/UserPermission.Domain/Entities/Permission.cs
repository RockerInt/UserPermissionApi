using Dsr.Architecture.Domain.Entities;

namespace UserPermission.Domain.Entities;

/// <summary>
/// Represents a permission in the user permission system.
/// </summary>
public class Permission() : Entity<int>(default)
{
    /// <summary>
    /// Gets or sets the employee forename associated with the permission.
    /// </summary>
    public string EmployeeForename { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the employee surname associated with the permission.
    /// </summary>
    public string EmployeeSurname { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the ID of the permission type.
    /// </summary>
    public int PermissionType { get; set; }

    /// <summary>
    /// Gets or sets the date of the permission.
    /// </summary>
    public DateTime PermissionDate { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the PermissionType object.
    /// </summary>
    public PermissionType? PermissionTypeObject { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Permission"/> class with specified values.
    /// </summary>
    /// <param name="employeeForename">The forename of the employee.</param>
    /// <param name="employeeSurname">The surname of the employee.</param>
    /// <param name="permissionType">The ID of the permission type.</param>
    /// <param name="permissionDate">The date of the permission.</param>
    public Permission(string employeeForename, string employeeSurname, int permissionType, DateTime permissionDate) : this()
        => (EmployeeForename, EmployeeSurname, PermissionType, PermissionDate) =
           (employeeForename, employeeSurname, permissionType, permissionDate);
    

}