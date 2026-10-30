using Preschool.Core.Common;
using Preschool.Core.Enums;

namespace Preschool.Core.Entities;

public class Enrollment : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int AcademicYearId { get; set; }
    public AcademicYear AcademicYear { get; set; } = null!;
    public DateTime EnrollmentDate { get; set; }
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Pending;
    public decimal TuitionFee { get; set; }
    public string? Notes { get; set; }
}