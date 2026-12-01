using DynamicsDashboard.Models;

namespace DynamicsDashboard.Services;

/// <summary>
/// Implementasi IAuthorizationDataService yang membaca data lewat IApiClient milik proyek Anda.
/// Hanya method GetListAsync di bawah yang menyentuh ApiClient, jadi cukup sesuaikan di satu tempat
/// agar cocok dengan signature IApiClient yang sebenarnya.
/// </summary>
public class ApiAuthorizationDataService : IAuthorizationDataService
{
    private readonly IApiClient _apiClient;

    public ApiAuthorizationDataService(IApiClient apiClient) => _apiClient = apiClient;

    // TODO: sesuaikan endpoint dengan route API Anda.
    public Task<List<SystemUser>> GetUsersAsync()            => GetListAsync<SystemUser>("api/system/users");
    public Task<List<SystemRoles>> GetRolesAsync()           => GetListAsync<SystemRoles>("api/system/roles");
    public Task<List<SystemUserRoles>> GetUserRolesAsync()   => GetListAsync<SystemUserRoles>("api/system/userroles");
    public Task<List<SystemObject>> GetObjectsAsync()        => GetListAsync<SystemObject>("api/system/objects");
    public Task<List<SystemPermission>> GetPermissionsAsync()=> GetListAsync<SystemPermission>("api/system/permissions");
    public Task<List<SystemUserMenu>> GetMenusAsync()        => GetListAsync<SystemUserMenu>("api/system/usermenus");

    // ASUMSI: IApiClient punya  Task<T?> GetAsync<T>(string url).
    // Jika signature Anda berbeda (mis. mengembalikan ApiResponse<T>, atau memakai nama lain),
    // ubah hanya baris di dalam method ini.
    private async Task<List<T>> GetListAsync<T>(string endpoint)
    {
        var result = await _apiClient.GetAsync<List<T>>(endpoint);
        return result ?? new List<T>();
    }
}
