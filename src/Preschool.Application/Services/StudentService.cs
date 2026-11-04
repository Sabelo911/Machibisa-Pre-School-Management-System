using Microsoft.EntityFrameworkCore;
using Preschool.Application.DTOs.Students;
using Preschool.Core.Entities;
using Preschool.Core.Interfaces;

namespace Preschool.Application.Services;

public class StudentService : IStudentService
{
    private readonly IGenericRepository<Student> _repo;
    private readonly IGenericRepository<IdNumberChangeLog> _auditRepo;

    public StudentService(
        IGenericRepository<Student> repo,
        IGenericRepository<IdNumberChangeLog> auditRepo)
    {
        _repo = repo;
        _auditRepo = auditRepo;
    }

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
                BirthCertificateNumber = x.BirthCertificateNumber,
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
                BirthCertificateNumber = x.BirthCertificateNumber,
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
                BirthCertificateNumber = x.BirthCertificateNumber,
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
        await EnsureBirthCertificateNumberNotTakenAsync(dto.BirthCertificateNumber, ignoreStudentId: null);

        var entity = new Student
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            BirthCertificateNumber = dto.BirthCertificateNumber.Trim(),
            DateOfBirth = dto.DateOfBirth.Date,
            Gender = dto.Gender?.Trim(),
            Allergies = dto.Allergies?.Trim(),
            MedicalNotes = dto.MedicalNotes?.Trim(),
            ClassroomId = dto.ClassroomId
        };

        var created = await _repo.AddAsync(entity);
        return created.Id;
    }

    public async Task UpdateAsync(UpdateStudentDto dto, string? changedByUserId)
    {
        var entity = await _repo.GetByIdAsync(dto.Id)
            ?? throw new InvalidOperationException($"Student {dto.Id} not found.");

        var newCertNumber = dto.BirthCertificateNumber.Trim();
        var oldCertNumber = entity.BirthCertificateNumber;

        if (!string.Equals(newCertNumber, oldCertNumber, StringComparison.Ordinal))
        {
            await EnsureBirthCertificateNumberNotTakenAsync(newCertNumber, ignoreStudentId: dto.Id);
        }

        entity.FirstName = dto.FirstName.Trim();
        entity.LastName = dto.LastName.Trim();
        entity.BirthCertificateNumber = newCertNumber;
        entity.DateOfBirth = dto.DateOfBirth.Date;
        entity.Gender = dto.Gender?.Trim();
        entity.Allergies = dto.Allergies?.Trim();
        entity.MedicalNotes = dto.MedicalNotes?.Trim();
        entity.ClassroomId = dto.ClassroomId;

        await _repo.UpdateAsync(entity);

        // Audit trail — only when the certificate number actually changed
        if (!string.Equals(newCertNumber, oldCertNumber, StringComparison.Ordinal))
        {
            await _auditRepo.AddAsync(new IdNumberChangeLog
            {
                EntityType = "Student",
                EntityId = entity.Id,
                OldValue = oldCertNumber,
                NewValue = newCertNumber,
                ChangedByUserId = changedByUserId
            });
        }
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

    private async Task EnsureBirthCertificateNumberNotTakenAsync(string certNumber, int? ignoreStudentId)
    {
        if (string.IsNullOrWhiteSpace(certNumber)) return;

        var normalized = certNumber.Trim().ToLowerInvariant();

        var clash = await _repo.Query()
            .IgnoreQueryFilters()  // soft-deleted students still own their cert number
            .Where(s => s.BirthCertificateNumber.ToLower() == normalized
                     && (ignoreStudentId == null || s.Id != ignoreStudentId))
            .AnyAsync();

        if (clash)
            throw new InvalidOperationException(
                "A student with this birth certificate number already exists (possibly archived).");
    }
}