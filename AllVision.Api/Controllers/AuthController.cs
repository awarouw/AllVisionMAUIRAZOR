using AllVision.Api.Models.DTOs;
using AllVision.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AllVision.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthenticationService authenticationService, ILogger<AuthController> logger)
    {
        _authenticationService = authenticationService;
        _logger = logger;
    }

    /// <summary>
    /// User login endpoint
    /// </summary>
    /// <param name="request">Login credentials (UserId and Password)</param>
    /// <returns>JWT token and user information if login is successful</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _authenticationService.LoginAsync(request);

            if (!response.Success)
            {
                return Unauthorized(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error in login endpoint: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new LoginResponse { Success = false, Message = "An error occurred during login" });
        }
    }

    /// <summary>
    /// Get current user information with permissions
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>User information and permissions</returns>
    [HttpGet("user/{userId}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetUserInfo(string userId)
    {
        try
        {
            var user = await _authenticationService.GetUserWithPermissionsAsync(userId);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting user info: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }
}
