using AllVision.Api.Data;
using AllVision.Api.Models.DTOs;
using AllVision.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AllVision.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PermissionController : ControllerBase
{
    private readonly Services.IAuthorizationService _authorizationService;
    private readonly ILogger<PermissionController> _logger;

    public PermissionController(Services.IAuthorizationService authorizationService, ILogger<PermissionController> logger)
    {
        _authorizationService = authorizationService;
        _logger = logger;
    }

    /// <summary>
    /// Get user permissions
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>User permissions for all objects</returns>
    [HttpGet("user/{userId}")]
    [ProducesResponseType(typeof(UserPermissionsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserPermissionsDto>> GetUserPermissions(string userId)
    {
        try
        {
            var permissions = await _authorizationService.GetUserPermissionsAsync(userId);

            if (permissions == null)
            {
                return NotFound(new { message = "User not found" });
            }

            return Ok(permissions);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting user permissions: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Check if user has permission for a specific object and action
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="objectId">Object ID</param>
    /// <param name="permission">Permission type (READ, INSERT, MODIFY, DELETE, EXECUTE)</param>
    /// <returns>True if user has permission, false otherwise</returns>
    [HttpGet("check/{userId}/{objectId}/{permission}")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<ActionResult<bool>> CheckPermission(string userId, string objectId, string permission)
    {
        try
        {
            var hasPermission = await _authorizationService.HasPermissionAsync(userId, objectId, permission);
            return Ok(hasPermission);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error checking permission: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError);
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

//public class PermissionDto
//{
//    public string ObjectId { get; set; } = string.Empty;
//    public string ObjectDesc { get; set; } = string.Empty;
//    public bool CanRead { get; set; }
//    public bool CanInsert { get; set; }
//    public bool CanModify { get; set; }
//    public bool CanDelete { get; set; }
//    public bool CanExecute { get; set; }
//}
