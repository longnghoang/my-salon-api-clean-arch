namespace MySalon.Domain.Common;

public abstract class Entity
{
    public long Id { get; protected set; }
    public string CreatedBy { get; protected set; } = string.Empty;
    public DateTime CreatedDateTime { get; protected set; }
    public string? UpdatedBy { get; protected set; }
    public DateTime? UpdatedDateTime { get; protected set; }
}
