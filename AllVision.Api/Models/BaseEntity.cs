namespace AllVision.Api.Models;

public class BaseEntity
{
    protected short _rowStatus = 0;
    protected string _createdBy = string.Empty;
    protected DateTime _createdTime = DateTime.Now;
    protected string _lastModifiedBy = string.Empty;
    protected DateTime _lastModifiedTime = DateTime.Now;

    public short RowStatus
    {
        get => _rowStatus;
        set => _rowStatus = value;
    }

    public string CreatedBy
    {
        get => _createdBy;
        set => _createdBy = value;
    }

    public DateTime CreatedTime
    {
        get => _createdTime;
        set => _createdTime = value;
    }

    public string LastModifiedBy
    {
        get => _lastModifiedBy;
        set => _lastModifiedBy = value;
    }

    public DateTime LastModifiedTime
    {
        get => _lastModifiedTime;
        set => _lastModifiedTime = value;
    }
}
