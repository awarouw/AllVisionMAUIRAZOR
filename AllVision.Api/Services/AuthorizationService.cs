using AllVision.Api.Models;
using AllVision.Api.Data;
using AllVision.Api.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AllVision.Api.Services;

public interface IAuthorizationService
{
    Task<bool> HasPermissionAsync(string userId, string objectId, string permission);
    Task<UserPermissionsDto?> GetUserPermissionsAsync(string userId);
}

public class AuthorizationService : IAuthorizationService
{
    private readonly AllVisionDbContext _context;
    private readonly ILogger<AuthorizationService> _logger;

    public AuthorizationService(AllVisionDbContext context, ILogger<AuthorizationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<bool> HasPermissionAsync(string userId, string objectId, string permission)
    {
        try
        {
            var user = await _context.SystemUsers
                .FirstOrDefaultAsync(u => u.UserId == userId && u.RowStatus == 0);

            if (user == null)
            {
                return false;
            }

            // Get user roles
            var userRoles = await _context.SystemUserRoles
                .Where(ur => ur.UserId == userId && ur.RowStatus == 0)
                .Select(ur => ur.RoleId)
                .ToListAsync();

            if (!userRoles.Any())
            {
                return false;
            }

            // Get permissions for this object
            var permissionRecord = await _context.SystemPermissions
                .FirstOrDefaultAsync(p =>
                    userRoles.Contains(p.RoleId) &&
                    p.ObjectId == objectId &&
                    p.RowStatus == 0);

            if (permissionRecord == null)
            {
                return false;
            }

            // Check specific permission
            return permission.ToUpperInvariant() switch
            {
                "READ" => permissionRecord.ReadData == 1,
                "INSERT" => permissionRecord.InsertData == 1,
                "MODIFY" => permissionRecord.ModifyData == 1,
                "DELETE" => permissionRecord.DeleteData == 1,
                "EXECUTE" => permissionRecord.ExecuteData == 1,
                _ => false
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error checking permission: {ex.Message}");
            return false;
        }
    }

    public async Task<UserPermissionsDto?> GetUserPermissionsAsync(string userId)
    {
        try
        {
            var user = await _context.SystemUsers
                .FirstOrDefaultAsync(u => u.UserId == userId && u.RowStatus == 0);

            if (user == null)
            {
                return null;
            }

            var userRoles = await _context.SystemUserRoles
                .Where(ur => ur.UserId == userId && ur.RowStatus == 0)
                .Select(ur => ur.RoleId)
                .ToListAsync();

            var permissions = await _context.SystemPermissions
                .Where(p => userRoles.Contains(p.RoleId) && p.RowStatus == 0)
                .Include(p => p.Object)
                .ToListAsync();

            var permissionDtos = permissions
                .GroupBy(p => p.ObjectId)
                .Select(g => new PermissionDto
                {
                    ObjectId = g.Key,
                    ObjectDesc = g.First().Object?.ObjectDesc ?? string.Empty,
                    CanRead = g.Any(p => p.ReadData == 1),
                    CanInsert = g.Any(p => p.InsertData == 1),
                    CanModify = g.Any(p => p.ModifyData == 1),
                    CanDelete = g.Any(p => p.DeleteData == 1),
                    CanExecute = g.Any(p => p.ExecuteData == 1)
                })
                .ToList();

            return new UserPermissionsDto
            {
                UserId = userId,
                UserName = user.UserName,
                Roles = userRoles,
                Permissions = permissionDtos
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting user permissions: {ex.Message}");
            return null;
        }
    }
}

public class UserPermissionsDto
{
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new List<string>();
    public List<PermissionDto> Permissions { get; set; } = new List<PermissionDto>();
}
