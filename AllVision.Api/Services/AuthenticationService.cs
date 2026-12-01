using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using AllVision.Api.Models;
using AllVision.Api.Models.DTOs;
using AllVision.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace AllVision.Api.Services;

public interface IAuthenticationService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<UserDto?> GetUserWithPermissionsAsync(string userId);
    string GenerateJwtToken(SystemUser user, List<string> roles);
}

public class AuthenticationService : IAuthenticationService
{
    private readonly AllVisionDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthenticationService> _logger;

    public AuthenticationService(AllVisionDbContext context, IConfiguration configuration, ILogger<AuthenticationService> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(request.UserId) || string.IsNullOrWhiteSpace(request.Password))
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "User ID and password are required"
                };
            }

            // Find user
            var user = await _context.SystemUsers
                .FirstOrDefaultAsync(u => u.UserId == request.UserId && u.RowStatus == 0);

            if (user == null)
            {
                _logger.LogWarning($"Login attempt failed for non-existent user: {request.UserId}");
                return new LoginResponse
                {
                    Success = false,
                    Message = "Invalid user ID or password"
                };
            }

            // Check if user is blocked
            if (user.Blocked == 1)
            {
                _logger.LogWarning($"Login attempt for blocked user: {request.UserId}");
                return new LoginResponse
                {
                    Success = false,
                    Message = "User account is blocked"
                };
            }

            // Check posting period
            if (user.AllowPostingFrom.HasValue && DateTime.Now < user.AllowPostingFrom)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "User account is not yet active"
                };
            }

            if (user.AllowPostingTo.HasValue && DateTime.Now > user.AllowPostingTo)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "User account has expired"
                };
            }

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.UserPassword))
            {
                _logger.LogWarning($"Login attempt with invalid password for user: {request.UserId}");
                return new LoginResponse
                {
                    Success = false,
                    Message = "Invalid user ID or password"
                };
            }

            // Get user with permissions
            var userDto = await GetUserWithPermissionsAsync(user.UserId);
            if (userDto == null)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Failed to load user permissions"
                };
            }

            // Generate JWT token
            var token = GenerateJwtToken(user, userDto.Roles);

            _logger.LogInformation($"Successful login for user: {request.UserId}");

            return new LoginResponse
            {
                Success = true,
                Message = "Login successful",
                Token = token,
                User = userDto
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during login: {ex.Message}");
            return new LoginResponse
            {
                Success = false,
                Message = "An error occurred during login"
            };
        }
    }

    public async Task<UserDto?> GetUserWithPermissionsAsync(string userId)
    {
        try
        {
            var user = await _context.SystemUsers
                .FirstOrDefaultAsync(u => u.UserId == userId && u.RowStatus == 0);

            if (user == null)
            {
                return null;
            }

            // Get user roles
            var roles = await _context.SystemUserRoles
                .Where(ur => ur.UserId == userId && ur.RowStatus == 0)
                .Select(ur => ur.RoleId)
                .ToListAsync();

            // Get user permissions
            var permissions = await _context.SystemPermissions
                .Where(p => roles.Contains(p.RoleId) && p.RowStatus == 0)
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

            return new UserDto
            {
                Id = user.Id,
                UserId = user.UserId,
                UserName = user.UserName,
                EMailAddress = user.EMailAddress,
                Roles = roles,
                Permissions = permissionDtos
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting user permissions: {ex.Message}");
            return null;
        }
    }

    public string GenerateJwtToken(SystemUser user, List<string> roles)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSettings["SecretKey"] ?? "your-secret-key-must-be-at-least-32-characters-long!"));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserId),
            new Claim("UserName", user.UserName),
            new Claim(ClaimTypes.Email, user.EMailAddress)
        };

        // Add roles as claims
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(int.Parse(jwtSettings["ExpirationHours"] ?? "24")),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
