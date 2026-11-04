using Preschool.Core.Common;

namespace Preschool.Core.Entities;

public class IdNumberChangeLog : BaseEntity
{
    public string EntityType { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string? OldValue { get; set; }
    public string NewValue { get; set; } = string.Empty;
    public string? ChangedByUserId { get; set; }
}