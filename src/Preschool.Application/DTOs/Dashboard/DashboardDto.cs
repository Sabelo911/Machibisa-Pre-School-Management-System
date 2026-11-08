namespace Preschool.Application.DTOs.Dashboard;

public class DashboardDto
{
    public StudentStats Students { get; set; } = new();
    public int GuardianCount { get; set; }
    public ClassroomStats Classrooms { get; set; } = new();
    public StaffStats Staff { get; set; } = new();
    public AcademicYearSummary? CurrentAcademicYear { get; set; }
    public IReadOnlyList<UpcomingBirthdayDto> UpcomingBirthdays { get; set; } = Array.Empty<UpcomingBirthdayDto>();
    public IReadOnlyList<RecentStudentDto> RecentStudents { get; set; } = Array.Empty<RecentStudentDto>();
}

public class StudentStats
{
    public int Total { get; set; }
    public int Incomplete { get; set; }         // no guardians
    public int EnrolledThisYear { get; set; }   // future — placeholder for now
}

public class ClassroomStats
{
    public int Total { get; set; }
    public int TotalCapacity { get; set; }
    public int TotalStudents { get; set; }

    public int UtilizationPercent
    {
        get
        {
            if (TotalCapacity == 0) return 0;
            return (int)Math.Round((TotalStudents * 100.0) / TotalCapacity);
        }
    }
}

public class StaffStats
{
    public int Active { get; set; }
    public int Inactive { get; set; }
    public int Total => Active + Inactive;
}

public class AcademicYearSummary
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public class UpcomingBirthdayDto
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string ClassroomName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public DateTime NextBirthday { get; set; }
    public int TurningAge { get; set; }
    public string WeekdayName => NextBirthday.ToString("dddd");
    public string DateDisplay => NextBirthday.ToString("dd MMM");
}

public class RecentStudentDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string ClassroomName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool HasGuardian { get; set; }
    public string? PhotoUrl { get; set; }
}