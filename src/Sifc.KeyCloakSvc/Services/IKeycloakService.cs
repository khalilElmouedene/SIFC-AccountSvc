using Sifc.KeyCloakSvc.Common;

namespace Sifc.KeyCloakSvc.Services;
public interface IKeycloakService
{
    Task<UserCreationResult> CreateUserWithEmailAsync(
        bool? enqueteurUser,
        string[]? communeLibelles,  
        Guid[]? communeIds,         
        string username,
        string email,
        string[] role,                
        string firstname,
        string lastname,
        string url,
        string? communeAttribute = "communeId");
    Task<(bool exists, string type)> CheckUserExistsAsync(string username, string email);
    Task<(bool success, string message)> DeleteUserAsync(string userId);
    Task<(bool success, string message)> UpdateUserStatusAsync(string userId, string email,bool enabled);
    Task<string> GetUserIdAsync(string username, string email);
    Task<(bool success, string message)> UpdateUserPasswordAsync(string userId, string newPassword);

    Task<(bool success, string message)> UpdateUserAsync(string? userId, string username, string email, string firstname, Guid? communeId, string communeLibelle);

    Task<(bool success, string message)> UpdateUserWithEmailAsync(
        string? userId,
        string[]? communeLibelles,
        Guid[]? communeIds,
        string username,
        string email,
        string[] roles,
        string firstname,
        string lastname,
        string? communeAttribute = "communeId");

    Task<(bool success, string message)> CreateCompositeRoleWithPermissionsAsync(string roleName, string description, string[] permissionNames);
    Task<(bool success, string message)> AddPermissionsToCompositeRoleAsync(string compositeRoleName, string[] permissionNames);
    Task<(bool success, string message)> RemovePermissionsFromCompositeRoleAsync(string compositeRoleName, string[] permissionNames);
    Task<(bool success, string message, List<RoleRepresentation> permissions)> GetCompositeRolePermissionsAsync(string compositeRoleName);
    Task<(bool success, string message, RoleWithPermissions roleDetails)> GetRoleWithPermissionsAsync(string roleName);
    Task<(bool success, string message)> UpdateCompositeRoleAsync(string roleName, string newDescription, string[] newPermissionNames);

}
