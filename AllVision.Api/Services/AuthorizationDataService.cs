using AllVision.Api.Models;

namespace DynamicsDashboard.Services;

/// <summary>
/// Kontrak sumber data. Ganti implementasinya dengan repository/API Anda
/// (Dapper, EF Core, atau REST) untuk membaca tabel System* yang sebenarnya.
/// </summary>
public interface IAuthorizationDataService
{
    Task<List<SystemUser>> GetUsersAsync();
    Task<List<SystemRoles>> GetRolesAsync();
    Task<List<SystemUserRoles>> GetUserRolesAsync();
    Task<List<SystemObject>> GetObjectsAsync();
    Task<List<SystemPermission>> GetPermissionsAsync();
    Task<List<SystemUserMenu>> GetMenusAsync();
}

/// <summary>Data contoh agar dashboard langsung tampil saat dijalankan.</summary>
public class SampleAuthorizationDataService : IAuthorizationDataService
{
    private static readonly string[] Roles = { "ADMIN", "FINANCE", "SALES", "PURCHASING", "WAREHOUSE", "HR" };
    private static readonly string[] Depts = { "IT", "FIN", "SLS", "PUR", "WH", "HR" };

    public Task<List<SystemUser>> GetUsersAsync()
    {
        var rnd = new Random(7);
        var list = Enumerable.Range(1, 48).Select(i => new SystemUser
        {
            Id = i,
            UserId = $"USR{i:000}",
            UserName = $"Pengguna {i:00}",
            EMailAddress = $"user{i:000}@perusahaan.co.id",
            DepartmentCode = Depts[rnd.Next(Depts.Length)],
            LocationCode = rnd.Next(2) == 0 ? "DPS" : "JKT",
            Blocked = (short)(rnd.Next(10) == 0 ? 1 : 0),
            MustChangePassword = (short)(rnd.Next(8) == 0 ? 1 : 0),
            LastModifiedTime = DateTime.Now.AddDays(-rnd.Next(1, 60)),
            LastModifiedBy = "ADMIN"
        }).ToList();
        return Task.FromResult(list);
    }

    public Task<List<SystemRoles>> GetRolesAsync() =>
        Task.FromResult(Roles.Select((r, i) => new SystemRoles { Id = i + 1, RoleId = r, Descriptions = $"Peran {r}" }).ToList());

    public async Task<List<SystemUserRoles>> GetUserRolesAsync()
    {
        var users = await GetUsersAsync();
        var rnd = new Random(11);
        return users.Select(u => new SystemUserRoles
        {
            Id = u.Id,
            UserId = u.UserId,
            RoleId = Roles[rnd.Next(Roles.Length)]
        }).ToList();
    }

    public Task<List<SystemObject>> GetObjectsAsync() =>
        Task.FromResult(Enumerable.Range(1, 24).Select(i => new SystemObject
        {
            Id = i,
            ObjectId = $"OBJ{i:000}",
            ObjectType = i % 3 == 0 ? "Report" : "Page",
            ObjectDesc = $"Objek {i:00}"
        }).ToList());

    public async Task<List<SystemPermission>> GetPermissionsAsync()
    {
        var objs = await GetObjectsAsync();
        var rnd = new Random(3);
        var result = new List<SystemPermission>();
        int id = 1;
        foreach (var role in Roles)
            foreach (var o in objs.Where(_ => rnd.Next(100) < 60))
                result.Add(new SystemPermission
                {
                    Id = id++,
                    RoleId = role,
                    ObjectId = o.ObjectId,
                    ReadData = 1,
                    InsertData = (short)rnd.Next(2),
                    ModifyData = (short)rnd.Next(2),
                    DeleteData = (short)(rnd.Next(4) == 0 ? 1 : 0),
                    ExecuteData = (short)rnd.Next(2)
                });
        return result;
    }

    public Task<List<SystemUserMenu>> GetMenusAsync() =>
        Task.FromResult(new List<SystemUserMenu>());
}
