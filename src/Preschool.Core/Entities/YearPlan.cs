using Preschool.Core.Common;

namespace Preschool.Core.Entities;

public class YearPlan : BaseEntity
{
    public int AcademicYearId { get; set; }
    public AcademicYear AcademicYear { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Theme { get; set; }

    public int? ResponsibleStaffId { get; set; }
    public Staff? ResponsibleStaff { get; set; }

    public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();
}