namespace AllVision.Api.Models.DTOs;

public class LoginRequest
{
    public string UserId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Token { get; set; }
    public UserDto? User { get; set; }
}

public class UserDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string EMailAddress { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new List<string>();
    public List<PermissionDto> Permissions { get; set; } = new List<PermissionDto>();
}

public class PermissionDto
{
    public string ObjectId { get; set; } = string.Empty;
    public string ObjectDesc { get; set; } = string.Empty;
    public bool CanRead { get; set; }
    public bool CanInsert { get; set; }
    public bool CanModify { get; set; }
    public bool CanDelete { get; set; }
    public bool CanExecute { get; set; }
}
