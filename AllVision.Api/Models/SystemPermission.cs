namespace AllVision.Api.Models;

public class SystemPermission : BaseEntity
{
    public int Id { get; set; }

    public string RoleId { get; set; } = string.Empty;

    public string ObjectId { get; set; } = string.Empty;

    public short ReadData { get; set; }

    public short InsertData { get; set; }

    public short ModifyData { get; set; }

    public short DeleteData { get; set; }

    public short ExecuteData { get; set; }

    public short ValueData { get; set; }

    // Navigation properties
    public virtual SystemRoles? Role { get; set; }
    public virtual SystemObject? Object { get; set; }
}
