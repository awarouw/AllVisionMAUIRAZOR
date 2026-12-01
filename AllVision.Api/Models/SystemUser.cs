namespace AllVision.Api.Models;

public class SystemUser : BaseEntity
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string UserPassword { get; set; } = string.Empty;

    public DateTime? AllowPostingFrom { get; set; }

    public DateTime? AllowPostingTo { get; set; }

    public short RegisterTime { get; set; }

    public string SalespersPurchCode { get; set; } = string.Empty;

    public string ApproverID { get; set; } = string.Empty;

    public decimal SalesAmountApprovalLimit { get; set; }

    public decimal PurchaseAmountApprovalLimit { get; set; }

    public short UnlimitedSalesApproval { get; set; }

    public short UnlimitedPurchaseApproval { get; set; }

    public string Substitute { get; set; } = string.Empty;

    public string EMailAddress { get; set; } = string.Empty;

    public int RequestAmountApprovalLimit { get; set; }

    public short UnlimitedRequestApproval { get; set; }

    public DateTime? AllowFAPostingFrom { get; set; }

    public DateTime? AllowFAPostingTo { get; set; }

    public string SalesRespCtrFilter { get; set; } = string.Empty;

    public string PurchaseRespCtrFilter { get; set; } = string.Empty;

    public string ServiceRespCtr_Filter { get; set; } = string.Empty;

    public string DepartmentCode { get; set; } = string.Empty;

    public string LocationCode { get; set; } = string.Empty;

    public short Blocked { get; set; }

    public short MustChangePassword { get; set; }

    // Navigation properties
    public virtual ICollection<SystemUserRoles> UserRoles { get; set; } = new List<SystemUserRoles>();
}
