using Microsoft.EntityFrameworkCore;
using Preschool.Application.DTOs.Classrooms;
using Preschool.Application.DTOs.Staff;
using Preschool.Core.Entities;
using Preschool.Core.Interfaces;

namespace Preschool.Application.Services;

public class ClassroomService : IClassroomService
{
    private readonly IGenericRepository<Classroom> _repo;
    private readonly IGenericRepository<Student> _studentRepo;
    private readonly IGenericRepository<Staff> _staffRepo;

    public ClassroomService(
        IGenericRepository<Classroom> repo,
        IGenericRepository<Student> studentRepo,
        IGenericRepository<Staff> staffRepo)
    {
        _repo = repo;
        _studentRepo = studentRepo;
        _staffRepo = staffRepo;
    }

    public async Task<IReadOnlyList<ClassroomDto>> GetAllAsync()
    {
        return await _repo.Query()
            .OrderBy(c => c.Name)
            .Select(c => new ClassroomDto
            {
                Id = c.Id,
                Name = c.Name,
                AgeGroup = c.AgeGroup,
                Capacity = c.Capacity,
                TeacherId = c.TeacherId,
                TeacherName = c.Teacher != null
                    ? c.Teacher.FirstName + " " + c.Teacher.LastName
                    : null,
                StudentCount = c.Students.Count(s => !s.IsDeleted)
            })
            .ToListAsync();
    }

    public async Task<ClassroomDto?> GetByIdAsync(int id)
    {
        return await _repo.Query()
            .Where(c => c.Id == id)
            .Select(c => new ClassroomDto
            {
                Id = c.Id,
                Name = c.Name,
                AgeGroup = c.AgeGroup,
                Capacity = c.Capacity,
                TeacherId = c.TeacherId,
                TeacherName = c.Teacher != null
                    ? c.Teacher.FirstName + " " + c.Teacher.LastName
                    : null,
                StudentCount = c.Students.Count(s => !s.IsDeleted)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<int> CreateAsync(CreateClassroomDto dto)
    {
        var entity = new Classroom
        {
            Name = dto.Name.Trim(),
            AgeGroup = dto.AgeGroup.Trim(),
            Capacity = dto.Capacity,
            TeacherId = dto.TeacherId
        };

        var created = await _repo.AddAsync(entity);
        return created.Id;
    }

    public async Task UpdateAsync(UpdateClassroomDto dto)
    {
        var entity = await _repo.GetByIdAsync(dto.Id)
            ?? throw new InvalidOperationException($"Classroom {dto.Id} not found.");

        // Guard: don't shrink capacity below current enrollment
        var currentCount = await _studentRepo.Query()
            .CountAsync(s => s.ClassroomId == dto.Id);

        if (dto.Capacity < currentCount)
            throw new InvalidOperationException(
                $"Capacity ({dto.Capacity}) cannot be less than current enrollment ({currentCount}).");

        entity.Name = dto.Name.Trim();
        entity.AgeGroup = dto.AgeGroup.Trim();
        entity.Capacity = dto.Capacity;
        entity.TeacherId = dto.TeacherId;

        await _repo.UpdateAsync(entity);
    }

    public async Task DeleteAsync(int id)
    {
        // Guard: can't delete a classroom with students
        var hasStudents = await _studentRepo.Query()
            .AnyAsync(s => s.ClassroomId == id);

        if (hasStudents)
            throw new InvalidOperationException(
                "Cannot delete a classroom that still has students. Move them first.");

        await _repo.DeleteAsync(id);
    }

    public async Task<IReadOnlyList<StaffDto>> GetAvailableTeachersAsync()
    {
        return await _staffRepo.Query()
            .Where(s => s.IsActive && s.Role == "Teacher")
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .Select(s => new StaffDto
            {
                Id = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Role = s.Role,
                Email = s.Email,
                PhoneNumber = s.PhoneNumber,
                HireDate = s.HireDate,
                Salary = s.Salary,
                IsActive = s.IsActive
            })
            .ToListAsync();
    }
}