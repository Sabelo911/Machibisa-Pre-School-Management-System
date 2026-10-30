using Preschool.Core.Common;
using Preschool.Core.Enums;

namespace Preschool.Core.Entities;

public class Reminder : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public ReminderType Type { get; set; }
    public bool SendEmailNotification { get; set; }

    public int? YearPlanId { get; set; }
    public YearPlan? YearPlan { get; set; }

    public int? AssignedStaffId { get; set; }
    public Staff? AssignedStaff { get; set; }
}