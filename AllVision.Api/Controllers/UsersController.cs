using AllVision.Api.Data;
using AllVision.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AllVision.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly AllVisionDbContext _context;
    private readonly ILogger<UsersController> _logger;

    public UsersController(AllVisionDbContext context, ILogger<UsersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all users
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "ADMINISTRATOR")]
    [ProducesResponseType(typeof(List<SystemUser>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<SystemUser>>> GetAllUsers()
    {
        try
        {
            var users = await _context.SystemUsers
                .Where(u => u.RowStatus == 0)
                .ToListAsync();

            // Hide passwords
            users.ForEach(u => u.UserPassword = string.Empty);

            return Ok(users);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting users: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    [HttpGet("{userId}")]
    [ProducesResponseType(typeof(SystemUser), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SystemUser>> GetUser(string userId)
    {
        try
        {
            var user = await _context.SystemUsers
                .FirstOrDefaultAsync(u => u.UserId == userId && u.RowStatus == 0);

            if (user == null)
            {
                return NotFound();
            }

            // Hide password
            user.UserPassword = string.Empty;

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting user: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Create new user
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "ADMINISTRATOR")]
    [ProducesResponseType(typeof(SystemUser), StatusCodes.Status201Created)]
    public async Task<ActionResult<SystemUser>> CreateUser([FromBody] SystemUser user)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(user.UserId))
            {
                return BadRequest("UserId is required");
            }

            // Check if user already exists
            if (await _context.SystemUsers.AnyAsync(u => u.UserId == user.UserId))
            {
                return BadRequest("User already exists");
            }

            // Hash password
            user.UserPassword = BCrypt.Net.BCrypt.HashPassword(user.UserPassword);
            user.RowStatus = 0;
            user.CreatedBy = User.FindFirst("UserName")?.Value ?? "SYSTEM";
            user.CreatedTime = DateTime.Now;

            _context.SystemUsers.Add(user);
            await _context.SaveChangesAsync();

            user.UserPassword = string.Empty;

            return CreatedAtAction(nameof(GetUser), new { userId = user.UserId }, user);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating user: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Update user
    /// </summary>
    [HttpPut("{userId}")]
    [Authorize(Roles = "ADMINISTRATOR")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateUser(string userId, [FromBody] SystemUser user)
    {
        try
        {
            var existingUser = await _context.SystemUsers
                .FirstOrDefaultAsync(u => u.UserId == userId && u.RowStatus == 0);

            if (existingUser == null)
            {
                return NotFound();
            }

            existingUser.UserName = user.UserName;
            existingUser.EMailAddress = user.EMailAddress;
            existingUser.AllowPostingFrom = user.AllowPostingFrom;
            existingUser.AllowPostingTo = user.AllowPostingTo;
            existingUser.SalesAmountApprovalLimit = user.SalesAmountApprovalLimit;
            existingUser.PurchaseAmountApprovalLimit = user.PurchaseAmountApprovalLimit;
            existingUser.Blocked = user.Blocked;
            existingUser.LastModifiedBy = User.FindFirst("UserName")?.Value ?? "SYSTEM";
            existingUser.LastModifiedTime = DateTime.Now;

            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating user: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Change user password
    /// </summary>
    [HttpPut("{userId}/change-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangePassword(string userId, [FromBody] ChangePasswordRequest request)
    {
        try
        {
            var user = await _context.SystemUsers
                .FirstOrDefaultAsync(u => u.UserId == userId && u.RowStatus == 0);

            if (user == null)
            {
                return NotFound();
            }

            // Verify old password
            if (!BCrypt.Net.BCrypt.Verify(request.OldPassword, user.UserPassword))
            {
                return BadRequest("Old password is incorrect");
            }

            // Update password
            user.UserPassword = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            user.MustChangePassword = 0;
            user.LastModifiedBy = User.FindFirst("UserName")?.Value ?? "SYSTEM";
            user.LastModifiedTime = DateTime.Now;

            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error changing password: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Assign role to user
    /// </summary>
    [HttpPost("{userId}/roles/{roleId}")]
    [Authorize(Roles = "ADMINISTRATOR")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> AssignRoleToUser(string userId, string roleId)
    {
        try
        {
            var user = await _context.SystemUsers.FirstOrDefaultAsync(u => u.UserId == userId);
            var role = await _context.SystemRoles.FirstOrDefaultAsync(r => r.RoleId == roleId);

            if (user == null || role == null)
            {
                return NotFound();
            }

            // Check if assignment already exists
            if (await _context.SystemUserRoles.AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleId))
            {
                return BadRequest("User already has this role");
            }

            var userRole = new SystemUserRoles
            {
                UserId = userId,
                RoleId = roleId,
                RowStatus = 0,
                CreatedBy = User.FindFirst("UserName")?.Value ?? "SYSTEM",
                CreatedTime = DateTime.Now
            };

            _context.SystemUserRoles.Add(userRole);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { userId = userId }, userRole);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error assigning role: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Remove role from user
    /// </summary>
    [HttpDelete("{userId}/roles/{roleId}")]
    [Authorize(Roles = "ADMINISTRATOR")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveRoleFromUser(string userId, string roleId)
    {
        try
        {
            var userRole = await _context.SystemUserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

            if (userRole == null)
            {
                return NotFound();
            }

            _context.SystemUserRoles.Remove(userRole);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error removing role: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }
}

public class ChangePasswordRequest
{
    public string OldPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
