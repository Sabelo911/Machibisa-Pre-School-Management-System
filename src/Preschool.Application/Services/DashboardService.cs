using Microsoft.EntityFrameworkCore;
using Preschool.Application.DTOs.Dashboard;
using Preschool.Core.Entities;
using Preschool.Core.Interfaces;

namespace Preschool.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IGenericRepository<Student> _studentRepo;
    private readonly IGenericRepository<Guardian> _guardianRepo;
    private readonly IGenericRepository<Classroom> _classroomRepo;
    private readonly IGenericRepository<Staff> _staffRepo;
    private readonly IGenericRepository<AcademicYear> _yearRepo;

    public DashboardService(
        IGenericRepository<Student> studentRepo,
        IGenericRepository<Guardian> guardianRepo,
        IGenericRepository<Classroom> classroomRepo,
        IGenericRepository<Staff> staffRepo,
        IGenericRepository<AcademicYear> yearRepo)
    {
        _studentRepo = studentRepo;
        _guardianRepo = guardianRepo;
        _classroomRepo = classroomRepo;
        _staffRepo = staffRepo;
        _yearRepo = yearRepo;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var dto = new DashboardDto
        {
            Students = await GetStudentStatsAsync(),
            GuardianCount = await _guardianRepo.Query().CountAsync(),
            Classrooms = await GetClassroomStatsAsync(),
            Staff = await GetStaffStatsAsync(),
            CurrentAcademicYear = await GetCurrentYearAsync(),
            UpcomingBirthdays = await GetUpcomingBirthdaysAsync(daysAhead: 7),
            RecentStudents = await GetRecentStudentsAsync(take: 5)
        };

        return dto;
    }

    private async Task<StudentStats> GetStudentStatsAsync()
    {
        var total = await _studentRepo.Query().CountAsync();
        var incomplete = await _studentRepo.Query()
            .CountAsync(s => !s.GuardianLinks.Any(g => !g.IsDeleted));

        return new StudentStats
        {
            Total = total,
            Incomplete = incomplete,
            EnrolledThisYear = 0  // placeholder until Enrollment lands
        };
    }

    private async Task<ClassroomStats> GetClassroomStatsAsync()
    {
        var classrooms = await _classroomRepo.Query()
            .Select(c => new { c.Capacity, StudentCount = c.Students.Count(s => !s.IsDeleted) })
            .ToListAsync();

        return new ClassroomStats
        {
            Total = classrooms.Count,
            TotalCapacity = classrooms.Sum(c => c.Capacity),
            TotalStudents = classrooms.Sum(c => c.StudentCount)
        };
    }

    private async Task<StaffStats> GetStaffStatsAsync()
    {
        var active = await _staffRepo.Query().CountAsync(s => s.IsActive);
        var inactive = await _staffRepo.Query().CountAsync(s => !s.IsActive);

        return new StaffStats { Active = active, Inactive = inactive };
    }

    private async Task<AcademicYearSummary?> GetCurrentYearAsync()
    {
        var active = await _yearRepo.Query()
            .Where(y => y.IsActive)
            .Select(y => new AcademicYearSummary
            {
                Id = y.Id,
                Name = y.Name,
                StartDate = y.StartDate,
                EndDate = y.EndDate
            })
            .FirstOrDefaultAsync();

        return active;
    }

    private async Task<IReadOnlyList<UpcomingBirthdayDto>> GetUpcomingBirthdaysAsync(int daysAhead)
    {
        var today = DateTime.UtcNow.Date;
        var cutoff = today.AddDays(daysAhead);

        // Load only birthdays for the next 7 days — small set.
        // We filter in memory because SQL Server can't easily compare (Month, Day)
        // across a year boundary without complex CASE logic.
        var candidates = await _studentRepo.Query()
            .Select(s => new
            {
                s.Id,
                s.FirstName,
                s.LastName,
                s.DateOfBirth,
                ClassroomName = s.Classroom != null ? s.Classroom.Name : string.Empty
            })
            .ToListAsync();

        var upcoming = new List<UpcomingBirthdayDto>();

        foreach (var c in candidates)
        {
            var nextBirthday = GetNextBirthday(c.DateOfBirth, today);
            if (nextBirthday >= today && nextBirthday <= cutoff)
            {
                upcoming.Add(new UpcomingBirthdayDto
                {
                    StudentId = c.Id,
                    FullName = $"{c.FirstName} {c.LastName}",
                    ClassroomName = c.ClassroomName,
                    DateOfBirth = c.DateOfBirth,
                    NextBirthday = nextBirthday,
                    TurningAge = nextBirthday.Year - c.DateOfBirth.Year
                });
            }
        }

        return upcoming
            .OrderBy(u => u.NextBirthday)
            .ToList();
    }

    private async Task<IReadOnlyList<RecentStudentDto>> GetRecentStudentsAsync(int take)
    {
        return await _studentRepo.Query()
            .OrderByDescending(s => s.CreatedAt)
            .Take(take)
            .Select(s => new RecentStudentDto
            {
                Id = s.Id,
                FullName = s.FirstName + " " + s.LastName,
                ClassroomName = s.Classroom != null ? s.Classroom.Name : string.Empty,
                CreatedAt = s.CreatedAt,
                HasGuardian = s.GuardianLinks.Any(g => !g.IsDeleted),
                PhotoUrl = s.PhotoUrl
            })
            .ToListAsync();
    }

    private static DateTime GetNextBirthday(DateTime dateOfBirth, DateTime today)
    {
        var thisYear = new DateTime(today.Year, dateOfBirth.Month, dateOfBirth.Day);

        // Handle Feb 29 birthdays — on non-leap years, treat as Feb 28
        if (dateOfBirth.Month == 2 && dateOfBirth.Day == 29 && !DateTime.IsLeapYear(today.Year))
            thisYear = new DateTime(today.Year, 2, 28);

        // If this year's birthday already passed, use next year
        if (thisYear < today)
        {
            var nextYearDay = dateOfBirth.Day;
            if (dateOfBirth.Month == 2 && dateOfBirth.Day == 29 && !DateTime.IsLeapYear(today.Year + 1))
                nextYearDay = 28;

            thisYear = new DateTime(today.Year + 1, dateOfBirth.Month, nextYearDay);
        }

        return thisYear;
    }
}