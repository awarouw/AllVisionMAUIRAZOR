namespace AllVision.Api.Models;

public class SystemUserRoles : BaseEntity
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string RoleId { get; set; } = string.Empty;

    // Navigation properties
    public virtual SystemUser? User { get; set; }
    public virtual SystemRoles? Role { get; set; }
}
