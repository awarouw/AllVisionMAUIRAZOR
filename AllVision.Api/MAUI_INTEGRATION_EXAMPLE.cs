// Example integration code for AllVision.Mobile to use the AllVision API

// File: AllVision.Mobile/Services/ApiClient.cs
using System.Net.Http.Json;

namespace AllVision.Mobile.Services;

public interface IApiClient
{
    Task<string> LoginAsync(string userId, string password);
    Task<T?> GetAsync<T>(string endpoint);
    Task<T> PostAsync<T>(string endpoint, object data);
    Task PutAsync(string endpoint, object data);
    Task DeleteAsync(string endpoint);
    string? GetStoredToken();
    void SetToken(string token);
    void ClearToken();
}

public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ISecureStorage _secureStorage;
    private const string TokenKey = "auth_token";
    private const string ApiBaseUrl = "http://localhost:5000/api";

    public ApiClient(ISecureStorage secureStorage)
    {
        _secureStorage = secureStorage;
        _httpClient = new HttpClient { BaseAddress = new Uri(ApiBaseUrl) };
    }

    public async Task<string> LoginAsync(string userId, string password)
    {
        try
        {
            var loginRequest = new { userId, password };
            var response = await _httpClient.PostAsJsonAsync("/auth/login", loginRequest);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsAsync<LoginResponse>();
                if (result?.Success == true && result.Token != null)
                {
                    await _secureStorage.SetAsync(TokenKey, result.Token);
                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", result.Token);
                    return result.Token;
                }
            }

            throw new Exception("Login failed");
        }
        catch (Exception ex)
        {
            throw new Exception($"Login error: {ex.Message}");
        }
    }

    public async Task<T?> GetAsync<T>(string endpoint)
    {
        try
        {
            var token = await _secureStorage.GetAsync(TokenKey);
            if (string.IsNullOrEmpty(token))
                throw new Exception("Not authenticated");

            SetAuthHeader(token);
            var response = await _httpClient.GetAsync(endpoint);
            return await response.Content.ReadAsAsync<T>();
        }
        catch (Exception ex)
        {
            throw new Exception($"Get request failed: {ex.Message}");
        }
    }

    public async Task<T> PostAsync<T>(string endpoint, object data)
    {
        try
        {
            var token = await _secureStorage.GetAsync(TokenKey);
            if (string.IsNullOrEmpty(token))
                throw new Exception("Not authenticated");

            SetAuthHeader(token);
            var response = await _httpClient.PostAsJsonAsync(endpoint, data);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsAsync<T>();
        }
        catch (Exception ex)
        {
            throw new Exception($"Post request failed: {ex.Message}");
        }
    }

    public async Task PutAsync(string endpoint, object data)
    {
        try
        {
            var token = await _secureStorage.GetAsync(TokenKey);
            if (string.IsNullOrEmpty(token))
                throw new Exception("Not authenticated");

            SetAuthHeader(token);
            var response = await _httpClient.PutAsJsonAsync(endpoint, data);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            throw new Exception($"Put request failed: {ex.Message}");
        }
    }

    public async Task DeleteAsync(string endpoint)
    {
        try
        {
            var token = await _secureStorage.GetAsync(TokenKey);
            if (string.IsNullOrEmpty(token))
                throw new Exception("Not authenticated");

            SetAuthHeader(token);
            var response = await _httpClient.DeleteAsync(endpoint);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            throw new Exception($"Delete request failed: {ex.Message}");
        }
    }

    public string? GetStoredToken()
    {
        return _secureStorage.GetAsync(TokenKey).Result;
    }

    public void SetToken(string token)
    {
        _secureStorage.SetAsync(TokenKey, token).Wait();
        SetAuthHeader(token);
    }

    public void ClearToken()
    {
        _secureStorage.Remove(TokenKey);
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    private void SetAuthHeader(string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }
}

public class LoginResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public string Token { get; set; }
    public UserDto User { get; set; }
}

public class UserDto
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public string UserName { get; set; }
    public string EMailAddress { get; set; }
    public List<string> Roles { get; set; }
    public List<PermissionDto> Permissions { get; set; }
}

public class PermissionDto
{
    public string ObjectId { get; set; }
    public string ObjectDesc { get; set; }
    public bool CanRead { get; set; }
    public bool CanInsert { get; set; }
    public bool CanModify { get; set; }
    public bool CanDelete { get; set; }
    public bool CanExecute { get; set; }
}

// ============================================================
// File: AllVision.Mobile/Services/AuthService.cs
// ============================================================

public interface IAuthService
{
    Task<bool> LoginAsync(string userId, string password);
    Task LogoutAsync();
    Task<UserDto?> GetCurrentUserAsync();
    Task<bool> HasPermissionAsync(string objectId, string permission);
    string? CurrentUserId { get; }
    UserDto? CurrentUser { get; }
}

public class AuthService : IAuthService
{
    private readonly IApiClient _apiClient;
    private UserDto? _currentUser;

    public string? CurrentUserId => _currentUser?.UserId;
    public UserDto? CurrentUser => _currentUser;

    public AuthService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<bool> LoginAsync(string userId, string password)
    {
        try
        {
            var token = await _apiClient.LoginAsync(userId, password);
            _currentUser = await GetCurrentUserAsync();
            return _currentUser != null;
        }
        catch
        {
            return false;
        }
    }

    public async Task LogoutAsync()
    {
        _apiClient.ClearToken();
        _currentUser = null;
        await Task.CompletedTask;
    }

    public async Task<UserDto?> GetCurrentUserAsync()
    {
        try
        {
            var token = _apiClient.GetStoredToken();
            if (string.IsNullOrEmpty(token))
                return null;

            if (_currentUser != null)
                return _currentUser;

            // In a real scenario, you'd decode the JWT to get the userId
            // For now, we'll need to store it during login
            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> HasPermissionAsync(string objectId, string permission)
    {
        try
        {
            if (_currentUser?.Permissions == null)
                return false;

            var permissionObj = _currentUser.Permissions.FirstOrDefault(p => p.ObjectId == objectId);
            if (permissionObj == null)
                return false;

            return permission.ToUpperInvariant() switch
            {
                "READ" => permissionObj.CanRead,
                "INSERT" => permissionObj.CanInsert,
                "MODIFY" => permissionObj.CanModify,
                "DELETE" => permissionObj.CanDelete,
                "EXECUTE" => permissionObj.CanExecute,
                _ => false
            };
        }
        catch
        {
            return false;
        }
    }
}

// ============================================================
// File: AllVision.Mobile/MauiProgram.cs (Dependency Injection)
// ============================================================

// Add to MauiProgram.cs:
/*
public static MauiApp CreateMauiApp()
{
    var builder = MauiApp.CreateBuilder();
    builder
        .UseMauiApp<App>()
        .ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
        });

    // Register Services
    builder.Services.AddSingleton<ISecureStorage, SecureStorage>();
    builder.Services.AddSingleton<IApiClient, ApiClient>();
    builder.Services.AddSingleton<IAuthService, AuthService>();

    // Register Pages
    builder.Services.AddSingleton<LoginPage>();
    builder.Services.AddSingleton<HomePage>();
    builder.Services.AddSingleton<UsersPage>();
    builder.Services.AddSingleton<RolesPage>();

    // Register ViewModels
    builder.Services.AddSingleton<LoginViewModel>();
    builder.Services.AddSingleton<HomeViewModel>();
    builder.Services.AddSingleton<UsersViewModel>();
    builder.Services.AddSingleton<RolesViewModel>();

    return builder.Build();
}
*/

// ============================================================
// File: AllVision.Mobile/ViewModels/LoginViewModel.cs
// ============================================================

/*
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AllVision.Mobile.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IAuthService _authService;
    private readonly INavigation _navigation;

    [ObservableProperty]
    private string userId = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private bool isLoading = false;

    [ObservableProperty]
    private string message = string.Empty;

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
        _navigation = Application.Current?.MainPage?.Navigation;
    }

    [RelayCommand]
    public async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(UserId) || string.IsNullOrWhiteSpace(Password))
        {
            Message = "Please enter User ID and Password";
            return;
        }

        IsLoading = true;
        Message = string.Empty;

        try
        {
            var success = await _authService.LoginAsync(UserId, Password);
            if (success)
            {
                // Navigate to home page
                await Shell.Current.GoToAsync("home");
            }
            else
            {
                Message = "Login failed. Please check credentials.";
            }
        }
        catch (Exception ex)
        {
            Message = $"Error: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
*/

// ============================================================
// File: AllVision.Mobile/Views/LoginPage.xaml.cs
// ============================================================

/*
using AllVision.Mobile.ViewModels;

namespace AllVision.Mobile.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
*/

// ============================================================
// File: AllVision.Mobile/Views/LoginPage.xaml
// ============================================================

/*
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             Title="AllVision Login"
             BackgroundColor="{AppThemeBinding Light={StaticResource White}, Dark={StaticResource Black}}">

    <VerticalStackLayout Padding="20" Spacing="20" VerticalOptions="Center">
        <Label 
            Text="AllVision ERP"
            FontSize="32"
            FontAttributes="Bold"
            HorizontalTextAlignment="Center"/>

        <Entry
            x:Name="UserIdEntry"
            Placeholder="User ID"
            Text="{Binding UserId}"
            Margin="0,20"/>

        <Entry
            x:Name="PasswordEntry"
            Placeholder="Password"
            Text="{Binding Password}"
            IsPassword="True"/>

        <Button
            Text="Login"
            Command="{Binding LoginCommand}"
            IsEnabled="{Binding IsLoading, Converter={StaticResource InvertedBoolConverter}}"/>

        <Label
            Text="{Binding Message}"
            TextColor="Red"
            HorizontalTextAlignment="Center"/>

        <ActivityIndicator
            IsRunning="{Binding IsLoading}"
            IsVisible="{Binding IsLoading}"/>
    </VerticalStackLayout>
</ContentPage>
*/

// ============================================================
// Quick Start Guide
// ============================================================

/*
1. Add the ApiClient service to MauiProgram.cs:
   builder.Services.AddSingleton<IApiClient, ApiClient>();
   builder.Services.AddSingleton<IAuthService, AuthService>();

2. In your login page/viewmodel:
   - Call authService.LoginAsync(userId, password)
   - Store the returned user info
   - Use user permissions to control UI visibility

3. For subsequent API calls:
   - Use apiClient.GetAsync<T>(), PostAsync<T>(), etc.
   - Token is automatically included in headers
   - Handle 401 responses by redirecting to login

4. Example permission check in UI:
   if (await authService.HasPermissionAsync("SALES", "INSERT"))
   {
       // Show create sales order button
   }

5. To logout:
   - Call authService.LogoutAsync()
   - Clear any cached user data
   - Navigate to login page
*/
