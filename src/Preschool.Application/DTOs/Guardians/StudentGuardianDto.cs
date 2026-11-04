namespace Preschool.Application.DTOs.Guardians;

public class StudentGuardianDto
{
    public int LinkId { get; set; }
    public int GuardianId { get; set; }
    public int StudentId { get; set; }

    // Guardian-side info (populated when listing from a student's perspective)
    public string GuardianFullName { get; set; } = string.Empty;
    public string GuardianPhoneNumber { get; set; } = string.Empty;
    public bool GuardianHasWhatsApp { get; set; }
    public string? GuardianEmail { get; set; }

    // Student-side info (populated when listing from a guardian's perspective)
    public string StudentFullName { get; set; } = string.Empty;
    public string StudentClassroomName { get; set; } = string.Empty;

    // Link-specific info
    public bool IsPrimary { get; set; }
    public string? RelationshipToStudent { get; set; }
}