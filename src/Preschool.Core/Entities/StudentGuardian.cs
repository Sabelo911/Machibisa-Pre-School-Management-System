using Preschool.Core.Common;

namespace Preschool.Core.Entities;

public class StudentGuardian : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int GuardianId { get; set; }
    public Guardian Guardian { get; set; } = null!;

    public bool IsPrimary { get; set; }
    public string? RelationshipToStudent { get; set; }
}