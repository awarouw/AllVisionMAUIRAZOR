namespace AllVision.Api.Models;

public class SystemRoles : BaseEntity
{
    public int Id { get; set; }

    public string RoleId { get; set; } = string.Empty;

    public string Descriptions { get; set; } = string.Empty;

    // Navigation properties
    public virtual ICollection<SystemUserRoles> UserRoles { get; set; } = new List<SystemUserRoles>();
    public virtual ICollection<SystemPermission> Permissions { get; set; } = new List<SystemPermission>();
    public virtual ICollection<SystemUserMenu> MenuItems { get; set; } = new List<SystemUserMenu>();
}
