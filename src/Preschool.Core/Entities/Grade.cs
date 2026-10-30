using Preschool.Core.Common;

namespace Preschool.Core.Entities;

public class Grade : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public string Subject { get; set; } = string.Empty;
    public string Term { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public string? Remarks { get; set; }
    public DateTime AssessmentDate { get; set; }
}