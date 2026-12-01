namespace AllVision.Api.Models;

public class SystemUserMenu : BaseEntity
{
    public int Id { get; set; }

    public string RoleId { get; set; } = string.Empty;

    public string ParentId { get; set; } = string.Empty;

    public string ChildId { get; set; } = string.Empty;

    public int SeqNo { get; set; }

    // Navigation properties
    public virtual SystemRoles? Role { get; set; }
}
