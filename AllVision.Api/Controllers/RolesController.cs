using AllVision.Api.Data;
using AllVision.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AllVision.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly AllVisionDbContext _context;
    private readonly ILogger<RolesController> _logger;

    public RolesController(AllVisionDbContext context, ILogger<RolesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all roles
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<SystemRoles>), StatusCodes.Status200OK)]
    [AllowAnonymous]
    public async Task<ActionResult<List<SystemRoles>>> GetAllRoles()
    {
        try
        {
            var roles = await _context.SystemRoles
                .Where(r => r.RowStatus == 0)
                .ToListAsync();

            return Ok(roles);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting roles: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Get role by ID
    /// </summary>
    [HttpGet("{roleId}")]
    [ProducesResponseType(typeof(SystemRoles), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SystemRoles>> GetRole(string roleId)
    {
        try
        {
            var role = await _context.SystemRoles
                .FirstOrDefaultAsync(r => r.RoleId == roleId && r.RowStatus == 0);

            if (role == null)
            {
                return NotFound();
            }

            return Ok(role);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting role: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Create new role
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "ADMINISTRATOR")]
    [ProducesResponseType(typeof(SystemRoles), StatusCodes.Status201Created)]
    public async Task<ActionResult<SystemRoles>> CreateRole([FromBody] SystemRoles role)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(role.RoleId))
            {
                return BadRequest("RoleId is required");
            }

            role.RowStatus = 0;
            role.CreatedBy = User.FindFirst("UserName")?.Value ?? "SYSTEM";
            role.CreatedTime = DateTime.Now;

            _context.SystemRoles.Add(role);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRole), new { roleId = role.RoleId }, role);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating role: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Update role
    /// </summary>
    [HttpPut("{roleId}")]
    [Authorize(Roles = "ADMINISTRATOR")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateRole(string roleId, [FromBody] SystemRoles role)
    {
        try
        {
            var existingRole = await _context.SystemRoles
                .FirstOrDefaultAsync(r => r.RoleId == roleId && r.RowStatus == 0);

            if (existingRole == null)
            {
                return NotFound();
            }

            existingRole.Descriptions = role.Descriptions;
            existingRole.LastModifiedBy = User.FindFirst("UserName")?.Value ?? "SYSTEM";
            existingRole.LastModifiedTime = DateTime.Now;

            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating role: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }
}
