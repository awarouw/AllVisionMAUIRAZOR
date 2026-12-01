using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Diagnostics;

namespace AllVision.Mobile.Services;

public interface IApiClient
{
    Task<LoginResponse?> LoginAsync(string userId, string password);
    Task<RegisterResponse?> RegisterAsync(RegisterRequest request);
    Task<UserPermissionsDto?> GetUserPermissionsAsync(string userId);
    Task<bool> CheckPermissionAsync(string userId, string objectId, string permission);
    Task LogoutAsync();
    string? GetStoredToken();
    void SetToken(string token);
    void ClearToken();
    bool IsAuthenticated { get; }
}

public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;
    private string? _token;
    private const string TokenKey = "auth_token";
    private const string ApiBaseUrl = "https://localhost:58978/api";

    public bool IsAuthenticated => !string.IsNullOrEmpty(_token);

    public ApiClient()
    {
        var handler = new HttpClientHandler();
        handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(ApiBaseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };

        // Load token from preferences if available
        if (Preferences.ContainsKey(TokenKey))
        {
            _token = Preferences.Get(TokenKey, string.Empty);
            SetAuthorizationHeader();
        }
    }

    public async Task<LoginResponse?> LoginAsync(string userId, string password)
    {
        try
        {
            var request = new { userId, password };
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (result?.Success == true && !string.IsNullOrEmpty(result.Token))
                {
                    SetToken(result.Token);
                    return result;
                }
            }

            return new LoginResponse
            {
                Success = false,
                Message = "Login failed. Please check your credentials."
            };
        }
        catch (Exception ex)
        {
            return new LoginResponse
            {
                Success = false,
                Message = $"Error: {ex.Message}"
            };
        }
    }

    public async Task<RegisterResponse?> RegisterAsync(RegisterRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<RegisterResponse>();
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return new RegisterResponse
            {
                Success = false,
                Message = $"Registration failed: {errorContent}"
            };
        }
        catch (Exception ex)
        {
            return new RegisterResponse
            {
                Success = false,
                Message = $"Error: {ex.Message}"
            };
        }
    }

    public async Task<UserPermissionsDto?> GetUserPermissionsAsync(string userId)
    {
        try
        {
            if (!IsAuthenticated)
                return null;

            var response = await _httpClient.GetAsync($"api/permission/user/{userId}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<UserPermissionsDto>();
            }

            return null;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error getting permissions: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> CheckPermissionAsync(string userId, string objectId, string permission)
    {
        try
        {
            if (!IsAuthenticated)
                return false;

            var response = await _httpClient.GetAsync($"api/permission/check/{userId}/{objectId}/{permission}");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<bool>();
                return result;
            }

            return false;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error checking permission: {ex.Message}");
            return false;
        }
    }

    public async Task LogoutAsync()
    {
        try
        {
            await _httpClient.PostAsync("api/auth/logout", null);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error logging out: {ex.Message}");
        }
        finally
        {
            ClearToken();
        }
    }

    public string? GetStoredToken() => _token;

    public void SetToken(string token)
    {
        _token = token;
        Preferences.Set(TokenKey, token);
        SetAuthorizationHeader();
    }

    public void ClearToken()
    {
        _token = null;
        if (Preferences.ContainsKey(TokenKey))
        {
            Preferences.Remove(TokenKey);
        }
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    private void SetAuthorizationHeader()
    {
        if (!string.IsNullOrEmpty(_token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
        }
    }
}

// DTOs
public class LoginRequest
{
    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("token")]
    public string Token { get; set; } = string.Empty;

    [JsonPropertyName("user")]
    public UserDto? User { get; set; }
}

public class RegisterRequest
{
    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;

    [JsonPropertyName("userName")]
    public string UserName { get; set; } = string.Empty;

    [JsonPropertyName("userEmail")]
    public string UserEmail { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;

    [JsonPropertyName("confirmPassword")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class RegisterResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}

public class UserDto
{
    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;

    [JsonPropertyName("userName")]
    public string UserName { get; set; } = string.Empty;

    [JsonPropertyName("userEmail")]
    public string UserEmail { get; set; } = string.Empty;
}

public class UserPermissionsDto
{
    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;

    [JsonPropertyName("userName")]
    public string UserName { get; set; } = string.Empty;

    [JsonPropertyName("roles")]
    public List<string> Roles { get; set; } = new();

    [JsonPropertyName("permissions")]
    public List<PermissionDto> Permissions { get; set; } = new();
}

public class PermissionDto
{
    [JsonPropertyName("objectId")]
    public string ObjectId { get; set; } = string.Empty;

    [JsonPropertyName("objectDesc")]
    public string ObjectDesc { get; set; } = string.Empty;

    [JsonPropertyName("canRead")]
    public bool CanRead { get; set; }

    [JsonPropertyName("canInsert")]
    public bool CanInsert { get; set; }

    [JsonPropertyName("canModify")]
    public bool CanModify { get; set; }

    [JsonPropertyName("canDelete")]
    public bool CanDelete { get; set; }

    [JsonPropertyName("canExecute")]
    public bool CanExecute { get; set; }
}
