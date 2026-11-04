using Microsoft.EntityFrameworkCore;
using Preschool.Application.DTOs.Guardians;
using Preschool.Core.Entities;
using Preschool.Core.Interfaces;

namespace Preschool.Application.Services;

public class GuardianService : IGuardianService
{
    private readonly IGenericRepository<Guardian> _guardianRepo;
    private readonly IGenericRepository<StudentGuardian> _linkRepo;
    private readonly IGenericRepository<Student> _studentRepo;
    private readonly IGenericRepository<IdNumberChangeLog> _auditRepo;

    public GuardianService(
        IGenericRepository<Guardian> guardianRepo,
        IGenericRepository<StudentGuardian> linkRepo,
        IGenericRepository<Student> studentRepo,
        IGenericRepository<IdNumberChangeLog> auditRepo)
    {
        _guardianRepo = guardianRepo;
        _linkRepo = linkRepo;
        _studentRepo = studentRepo;
        _auditRepo = auditRepo;
    }

    // ----- Guardian person CRUD -----

    public async Task<IReadOnlyList<GuardianDto>> GetAllAsync(string? search)
    {
        var query = _guardianRepo.Query();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(g =>
                g.FullName.Contains(s) ||
                g.PhoneNumber.Contains(s));
        }

        return await query
            .OrderBy(g => g.FullName)
            .Select(g => new GuardianDto
            {
                Id = g.Id,
                FullName = g.FullName,
                IdNumber = g.IdNumber,
                PhoneNumber = g.PhoneNumber,
                HasWhatsApp = g.HasWhatsApp,
                Email = g.Email,
                Address = g.Address,
                StudentCount = g.StudentLinks.Count(l => !l.IsDeleted)
            })
            .ToListAsync();
    }

    public async Task<GuardianDto?> GetByIdAsync(int id)
    {
        var entity = await _guardianRepo.GetByIdAsync(id);
        if (entity is null) return null;

        var studentCount = await _linkRepo.Query()
            .CountAsync(l => l.GuardianId == id && !l.IsDeleted);

        return new GuardianDto
        {
            Id = entity.Id,
            FullName = entity.FullName,
            IdNumber = entity.IdNumber,
            PhoneNumber = entity.PhoneNumber,
            HasWhatsApp = entity.HasWhatsApp,
            Email = entity.Email,
            Address = entity.Address,
            StudentCount = studentCount
        };
    }

    public async Task<int> CreateAsync(CreateGuardianDto dto)
    {
        await EnsureEmailNotTakenAsync(dto.Email, ignoreGuardianId: null);
        await EnsureIdNumberNotTakenAsync(dto.IdNumber, ignoreGuardianId: null);

        var entity = new Guardian
        {
            FullName = dto.FullName.Trim(),
            IdNumber = dto.IdNumber.Trim(),
            PhoneNumber = dto.PhoneNumber.Trim(),
            HasWhatsApp = dto.HasWhatsApp,
            Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim(),
            Address = string.IsNullOrWhiteSpace(dto.Address) ? null : dto.Address.Trim()
        };

        var created = await _guardianRepo.AddAsync(entity);
        return created.Id;
    }

      public async Task UpdateAsync(UpdateGuardianDto dto, string? changedByUserId)
    {
        await EnsureEmailNotTakenAsync(dto.Email, ignoreGuardianId: dto.Id);

        var entity = await _guardianRepo.GetByIdAsync(dto.Id)
            ?? throw new InvalidOperationException($"Guardian {dto.Id} not found.");

        var newIdNumber = dto.IdNumber.Trim();
        var oldIdNumber = entity.IdNumber;

        if (!string.Equals(newIdNumber, oldIdNumber, StringComparison.Ordinal))
        {
            await EnsureIdNumberNotTakenAsync(newIdNumber, ignoreGuardianId: dto.Id);
        }

        entity.FullName = dto.FullName.Trim();
        entity.IdNumber = newIdNumber;
        entity.PhoneNumber = dto.PhoneNumber.Trim();
        entity.HasWhatsApp = dto.HasWhatsApp;
        entity.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
        entity.Address = string.IsNullOrWhiteSpace(dto.Address) ? null : dto.Address.Trim();

        await _guardianRepo.UpdateAsync(entity);

        // Audit trail — only when the ID number actually changed
        if (!string.Equals(newIdNumber, oldIdNumber, StringComparison.Ordinal))
        {
            await _auditRepo.AddAsync(new IdNumberChangeLog
            {
                EntityType = "Guardian",
                EntityId = entity.Id,
                OldValue = oldIdNumber,
                NewValue = newIdNumber,
                ChangedByUserId = changedByUserId
            });
        }
    }

    public async Task DeleteAsync(int id)
    {
        var activeLinks = await _linkRepo.Query()
            .CountAsync(l => l.GuardianId == id);

        if (activeLinks > 0)
            throw new InvalidOperationException(
                $"Cannot delete this guardian — they are linked to {activeLinks} student(s). Unlink first.");

        await _guardianRepo.DeleteAsync(id);
    }

    // ----- Links -----

    public async Task<IReadOnlyList<StudentGuardianDto>> GetGuardiansForStudentAsync(int studentId)
    {
        return await _linkRepo.Query()
            .Where(l => l.StudentId == studentId)
            .OrderByDescending(l => l.IsPrimary)
            .ThenBy(l => l.Guardian.FullName)
            .Select(l => new StudentGuardianDto
            {
                LinkId = l.Id,
                GuardianId = l.GuardianId,
                StudentId = l.StudentId,
                GuardianFullName = l.Guardian.FullName,
                GuardianPhoneNumber = l.Guardian.PhoneNumber,
                GuardianHasWhatsApp = l.Guardian.HasWhatsApp,
                GuardianEmail = l.Guardian.Email,
                IsPrimary = l.IsPrimary,
                RelationshipToStudent = l.RelationshipToStudent
            })
            .ToListAsync();
    }

    public async Task<IReadOnlyList<StudentGuardianDto>> GetStudentsForGuardianAsync(int guardianId)
    {
        return await _linkRepo.Query()
            .Where(l => l.GuardianId == guardianId)
            .OrderBy(l => l.Student.LastName)
            .ThenBy(l => l.Student.FirstName)
            .Select(l => new StudentGuardianDto
            {
                LinkId = l.Id,
                GuardianId = l.GuardianId,
                StudentId = l.StudentId,
                StudentFullName = l.Student.FirstName + " " + l.Student.LastName,
                StudentClassroomName = l.Student.Classroom != null ? l.Student.Classroom.Name : string.Empty,
                IsPrimary = l.IsPrimary,
                RelationshipToStudent = l.RelationshipToStudent
            })
            .ToListAsync();
    }

    public async Task<int> CreateAndLinkAsync(
        CreateGuardianDto dto, int studentId, bool isPrimary, string? relationship)
    {
        // Verify student exists (fail early with a clear message)
        var studentExists = await _studentRepo.ExistsAsync(studentId);
        if (!studentExists)
            throw new InvalidOperationException($"Student {studentId} not found.");

        var guardianId = await CreateAsync(dto);

        var link = new StudentGuardian
        {
            StudentId = studentId,
            GuardianId = guardianId,
            IsPrimary = isPrimary,
            RelationshipToStudent = string.IsNullOrWhiteSpace(relationship) ? null : relationship.Trim()
        };

        // If this link is primary, clear other primaries for this student
        if (isPrimary)
            await ClearOtherPrimariesAsync(studentId, exceptLinkId: null);

        await _linkRepo.AddAsync(link);

        return link.Id;
    }

    public async Task<int> LinkExistingAsync(CreateGuardianLinkDto dto)
    {
        var guardianExists = await _guardianRepo.ExistsAsync(dto.GuardianId);
        if (!guardianExists)
            throw new InvalidOperationException($"Guardian {dto.GuardianId} not found.");

        var studentExists = await _studentRepo.ExistsAsync(dto.StudentId);
        if (!studentExists)
            throw new InvalidOperationException($"Student {dto.StudentId} not found.");

        // Active duplicate? Reject.
        var alreadyLinked = await _linkRepo.Query()
            .AnyAsync(l => l.StudentId == dto.StudentId && l.GuardianId == dto.GuardianId);

        if (alreadyLinked)
            throw new InvalidOperationException("This guardian is already linked to this student.");

        // Soft-deleted link exists? Restore it instead of inserting a new one.
        var deletedLink = await _linkRepo.Query()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(l => l.StudentId == dto.StudentId
                                   && l.GuardianId == dto.GuardianId
                                   && l.IsDeleted);

        if (deletedLink is not null)
        {
            if (dto.IsPrimary)
                await ClearOtherPrimariesAsync(dto.StudentId, exceptLinkId: deletedLink.Id);

            deletedLink.IsDeleted = false;
            deletedLink.IsPrimary = dto.IsPrimary;
            deletedLink.RelationshipToStudent = string.IsNullOrWhiteSpace(dto.RelationshipToStudent)
                ? null
                : dto.RelationshipToStudent.Trim();
            deletedLink.UpdatedAt = DateTime.UtcNow;

            await _linkRepo.UpdateAsync(deletedLink);
            return deletedLink.Id;
        }

        // Fresh link.
        if (dto.IsPrimary)
            await ClearOtherPrimariesAsync(dto.StudentId, exceptLinkId: null);

        var link = new StudentGuardian
        {
            StudentId = dto.StudentId,
            GuardianId = dto.GuardianId,
            IsPrimary = dto.IsPrimary,
            RelationshipToStudent = string.IsNullOrWhiteSpace(dto.RelationshipToStudent)
                ? null
                : dto.RelationshipToStudent.Trim()
        };

        await _linkRepo.AddAsync(link);
        return link.Id;
    }

    public async Task UnlinkAsync(int linkId)
    {
        var link = await _linkRepo.GetByIdAsync(linkId)
            ?? throw new InvalidOperationException($"Link {linkId} not found.");

        await _linkRepo.DeleteAsync(link.Id);
    }

    public async Task SetPrimaryAsync(int linkId)
    {
        var link = await _linkRepo.GetByIdAsync(linkId)
            ?? throw new InvalidOperationException($"Link {linkId} not found.");

        if (link.IsPrimary)
            return; // already primary

        await ClearOtherPrimariesAsync(link.StudentId, exceptLinkId: link.Id);

        link.IsPrimary = true;
        await _linkRepo.UpdateAsync(link);
    }

    // ----- Helpers -----

    private async Task ClearOtherPrimariesAsync(int studentId, int? exceptLinkId)
    {
        var others = await _linkRepo.Query()
            .Where(l => l.StudentId == studentId
                     && l.IsPrimary
                     && (exceptLinkId == null || l.Id != exceptLinkId))
            .ToListAsync();

        foreach (var other in others)
        {
            other.IsPrimary = false;
            await _linkRepo.UpdateAsync(other);
        }
    }

    private async Task EnsureEmailNotTakenAsync(string? email, int? ignoreGuardianId)
    {
        if (string.IsNullOrWhiteSpace(email)) return;

        var normalized = email.Trim().ToLowerInvariant();

        var clash = await _guardianRepo.Query()
            .Where(g => g.Email != null
                     && g.Email.ToLower() == normalized
                     && (ignoreGuardianId == null || g.Id != ignoreGuardianId))
            .AnyAsync();

        if (clash)
            throw new InvalidOperationException("Another guardian already has this email.");
    }

        private async Task EnsureIdNumberNotTakenAsync(string idNumber, int? ignoreGuardianId)
    {
        if (string.IsNullOrWhiteSpace(idNumber)) return;

        var normalized = idNumber.Trim().ToLowerInvariant();

        var clash = await _guardianRepo.Query()
            .IgnoreQueryFilters()  // soft-deleted guardians still own their ID number
            .Where(g => g.IdNumber.ToLower() == normalized
                     && (ignoreGuardianId == null || g.Id != ignoreGuardianId))
            .AnyAsync();

        if (clash)
            throw new InvalidOperationException(
                "A guardian with this ID number already exists (possibly archived).");
    }
}