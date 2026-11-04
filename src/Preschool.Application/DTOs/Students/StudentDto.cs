namespace Preschool.Application.DTOs.Students;

public class StudentDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string BirthCertificateNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? PhotoUrl { get; set; }
    public string? Allergies { get; set; }
    public string? MedicalNotes { get; set; }
    public int ClassroomId { get; set; }
    public string ClassroomName { get; set; } = string.Empty;
    public int GuardianCount { get; set; }
    public bool HasGuardian => GuardianCount > 0;

    public int AgeYears
    {
        get
        {
            var today = DateTime.UtcNow.Date;
            var age = today.Year - DateOfBirth.Year;
            if (DateOfBirth.Date > today.AddYears(-age)) age--;
            return age < 0 ? 0 : age;
        }
    }

    public int AgeMonths
    {
        get
        {
            var today = DateTime.UtcNow.Date;
            var months = (today.Year - DateOfBirth.Year) * 12 + today.Month - DateOfBirth.Month;
            if (today.Day < DateOfBirth.Day) months--;
            return months < 0 ? 0 : months;
        }
    }
}