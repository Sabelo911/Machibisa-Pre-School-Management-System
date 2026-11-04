using Microsoft.EntityFrameworkCore;
using Preschool.Application.DTOs.Students;
using Preschool.Core.Entities;
using Preschool.Core.Interfaces;

namespace Preschool.Application.Services;

public class StudentService : IStudentService
{
    private readonly IGenericRepository<Student> _repo;

    public StudentService(IGenericRepository<Student> repo) => _repo = repo;

    public async Task<(IReadOnlyList<StudentDto> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? search, int? classroomId, bool? incompleteOnly)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;

        var query = _repo.Query();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(x =>
                x.FirstName.Contains(s) ||
                x.LastName.Contains(s));
        }

        if (classroomId.HasValue)
            query = query.Where(x => x.ClassroomId == classroomId.Value);

        if (incompleteOnly == true)
            query = query.Where(x => !x.GuardianLinks.Any(g => !g.IsDeleted));

        var total = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new StudentDto
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                DateOfBirth = x.DateOfBirth,
                Gender = x.Gender,
                PhotoUrl = x.PhotoUrl,
                Allergies = x.Allergies,
                MedicalNotes = x.MedicalNotes,
                ClassroomId = x.ClassroomId,
                ClassroomName = x.Classroom != null ? x.Classroom.Name : string.Empty,
                GuardianCount = x.GuardianLinks.Count(g => !g.IsDeleted)
            })
            .ToListAsync();

        return (items, total);
    }

    public async Task<StudentDto?> GetByIdAsync(int id)
    {
        return await _repo.Query()
            .Where(x => x.Id == id)
            .Select(x => new StudentDto
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                DateOfBirth = x.DateOfBirth,
                Gender = x.Gender,
                PhotoUrl = x.PhotoUrl,
                Allergies = x.Allergies,
                MedicalNotes = x.MedicalNotes,
                ClassroomId = x.ClassroomId,
                ClassroomName = x.Classroom != null ? x.Classroom.Name : string.Empty,
                GuardianCount = x.GuardianLinks.Count(g => !g.IsDeleted)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<IReadOnlyList<StudentDto>> GetByClassroomAsync(int classroomId)
    {
        return await _repo.Query()
            .Where(x => x.ClassroomId == classroomId)
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .Select(x => new StudentDto
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                DateOfBirth = x.DateOfBirth,
                Gender = x.Gender,
                PhotoUrl = x.PhotoUrl,
                Allergies = x.Allergies,
                MedicalNotes = x.MedicalNotes,
                ClassroomId = x.ClassroomId,
                ClassroomName = x.Classroom != null ? x.Classroom.Name : string.Empty,
                GuardianCount = x.GuardianLinks.Count(g => !g.IsDeleted)
            })
            .ToListAsync();
    }

    public async Task<int> CreateAsync(CreateStudentDto dto)
    {
        var entity = new Student
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            DateOfBirth = dto.DateOfBirth.Date,
            Gender = dto.Gender?.Trim(),
            Allergies = dto.Allergies?.Trim(),
            MedicalNotes = dto.MedicalNotes?.Trim(),
            ClassroomId = dto.ClassroomId
        };

        var created = await _repo.AddAsync(entity);
        return created.Id;
    }

    public async Task UpdateAsync(UpdateStudentDto dto)
    {
        var entity = await _repo.GetByIdAsync(dto.Id)
            ?? throw new InvalidOperationException($"Student {dto.Id} not found.");

        entity.FirstName = dto.FirstName.Trim();
        entity.LastName = dto.LastName.Trim();
        entity.DateOfBirth = dto.DateOfBirth.Date;
        entity.Gender = dto.Gender?.Trim();
        entity.Allergies = dto.Allergies?.Trim();
        entity.MedicalNotes = dto.MedicalNotes?.Trim();
        entity.ClassroomId = dto.ClassroomId;

        await _repo.UpdateAsync(entity);
    }

    public async Task DeleteAsync(int id)
    {
        await _repo.DeleteAsync(id);
    }

    public async Task SetPhotoAsync(int id, string photoUrl)
    {
        var entity = await _repo.GetByIdAsync(id)
            ?? throw new InvalidOperationException($"Student {id} not found.");

        entity.PhotoUrl = photoUrl;
        await _repo.UpdateAsync(entity);
    }
}