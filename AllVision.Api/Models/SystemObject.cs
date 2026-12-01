namespace AllVision.Api.Models;

public class SystemObject : BaseEntity
{
    public int Id { get; set; }

    public string ObjectId { get; set; } = string.Empty;

    public string ObjectType { get; set; } = string.Empty;

    public string ObjectDesc { get; set; } = string.Empty;

    public string ObjectIcon { get; set; } = string.Empty;

    public string ObjectSystemName { get; set; } = string.Empty;

    public string ObjectSystemArg { get; set; } = string.Empty;

    public string ObjectSystemImageFileName { get; set; } = string.Empty;

    public string UrlObjectName { get; set; } = string.Empty;

    // Navigation properties
    public virtual ICollection<SystemPermission> Permissions { get; set; } = new List<SystemPermission>();
}
