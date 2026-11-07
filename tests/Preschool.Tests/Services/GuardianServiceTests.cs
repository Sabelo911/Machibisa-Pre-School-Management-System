using Microsoft.EntityFrameworkCore;
using Preschool.Application.DTOs.Guardians;
using Preschool.Application.Services;
using Preschool.Core.Entities;
using Preschool.Infrastructure.Data;
using Preschool.Infrastructure.Repositories;

namespace Preschool.Tests.Services;

public class GuardianServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly GuardianService _sut;

    public GuardianServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _sut = new GuardianService(
            new GenericRepository<Guardian>(_db),
            new GenericRepository<StudentGuardian>(_db),
            new GenericRepository<Student>(_db),
            new GenericRepository<IdNumberChangeLog>(_db));
    }

    public void Dispose() => _db.Dispose();

    // ---------- Helpers ----------

    private async Task<Classroom> SeedClassroomAsync(string name = "Sunflowers")
    {
        var classroom = new Classroom { Name = name, AgeGroup = "3-4 years", Capacity = 20 };
        _db.Classrooms.Add(classroom);
        await _db.SaveChangesAsync();
        return classroom;
    }

    private async Task<Student> SeedStudentAsync(int classroomId, string first = "Thabo", string cert = "1000000000001")
    {
        var student = new Student
        {
            FirstName = first,
            LastName = "Mokoena",
            BirthCertificateNumber = cert,
            DateOfBirth = new DateTime(2022, 3, 15),
            ClassroomId = classroomId
        };
        _db.Students.Add(student);
        await _db.SaveChangesAsync();
        return student;
    }

    private async Task<Guardian> SeedGuardianAsync(string fullName = "Thandi Mokoena", string idNumber = "8501015800083")
    {
        var guardian = new Guardian
        {
            FullName = fullName,
            IdNumber = idNumber,
            PhoneNumber = "0825551234",
            HasWhatsApp = true,
            Email = $"{idNumber}@test.local"
        };
        _db.Guardians.Add(guardian);
        await _db.SaveChangesAsync();
        return guardian;
    }

    // ---------- Test 1: guardians for student ordered primary first ----------

    [Fact]
    public async Task GetGuardiansForStudentAsync_OrdersPrimaryFirst()
    {
        var classroom = await SeedClassroomAsync();
        var student = await SeedStudentAsync(classroom.Id);

        var guardianA = await SeedGuardianAsync("Alice", "1000000000001");
        var guardianB = await SeedGuardianAsync("Bob", "1000000000002");
        var guardianC = await SeedGuardianAsync("Carol", "1000000000003");

        _db.StudentGuardians.AddRange(
            new StudentGuardian { StudentId = student.Id, GuardianId = guardianA.Id, IsPrimary = false },
            new StudentGuardian { StudentId = student.Id, GuardianId = guardianB.Id, IsPrimary = true },
            new StudentGuardian { StudentId = student.Id, GuardianId = guardianC.Id, IsPrimary = false });
        await _db.SaveChangesAsync();

        var result = await _sut.GetGuardiansForStudentAsync(student.Id);

        Assert.Equal(3, result.Count);
        Assert.True(result[0].IsPrimary);
        Assert.Equal(guardianB.Id, result[0].GuardianId);
        // Remaining two alphabetical
        Assert.Equal("Alice", result[1].GuardianFullName);
        Assert.Equal("Carol", result[2].GuardianFullName);
    }

    // ---------- Test 2: CreateAndLinkAsync creates guardian + link ----------

    [Fact]
    public async Task CreateAndLinkAsync_CreatesGuardianAndLink()
    {
        var classroom = await SeedClassroomAsync();
        var student = await SeedStudentAsync(classroom.Id);

        var dto = new CreateGuardianDto
        {
            FullName = "Thandi Mokoena",
            IdNumber = "8501015800083",
            PhoneNumber = "0825551234",
            HasWhatsApp = true,
            Email = "thandi@test.local"
        };

        var linkId = await _sut.CreateAndLinkAsync(dto, student.Id, isPrimary: true, relationship: "Mother");

        var guardian = await _db.Guardians.SingleAsync();
        var link = await _db.StudentGuardians.SingleAsync();

        Assert.Equal("Thandi Mokoena", guardian.FullName);
        Assert.True(link.IsPrimary);
        Assert.Equal("Mother", link.RelationshipToStudent);
        Assert.Equal(link.Id, linkId);
    }

    // ---------- Test 3: LinkExistingAsync restores soft-deleted link ----------

    [Fact]
    public async Task LinkExistingAsync_RestoresSoftDeletedLink()
    {
        var classroom = await SeedClassroomAsync();
        var student = await SeedStudentAsync(classroom.Id);
        var guardian = await SeedGuardianAsync();

        // Simulate a previously-linked-then-unlinked pair
        _db.StudentGuardians.Add(new StudentGuardian
        {
            StudentId = student.Id,
            GuardianId = guardian.Id,
            IsPrimary = false,
            RelationshipToStudent = "Old relationship",
            IsDeleted = true
        });
        await _db.SaveChangesAsync();

        var originalLink = await _db.StudentGuardians.IgnoreQueryFilters().SingleAsync();
        Assert.True(originalLink.IsDeleted);

        var dto = new CreateGuardianLinkDto
        {
            StudentId = student.Id,
            GuardianId = guardian.Id,
            IsPrimary = true,
            RelationshipToStudent = "Mother"
        };

        var returnedLinkId = await _sut.LinkExistingAsync(dto);

        // Same row restored, not a new one
        Assert.Equal(originalLink.Id, returnedLinkId);
        var restoredLink = await _db.StudentGuardians.SingleAsync(); // soft-delete filter now hides nothing — only 1 row
        Assert.False(restoredLink.IsDeleted);
        Assert.True(restoredLink.IsPrimary);
        Assert.Equal("Mother", restoredLink.RelationshipToStudent);
    }

    // ---------- Test 4: SetPrimaryAsync clears previous primary ----------

    [Fact]
    public async Task SetPrimaryAsync_ClearsOtherPrimaries()
    {
        var classroom = await SeedClassroomAsync();
        var student = await SeedStudentAsync(classroom.Id);
        var guardianA = await SeedGuardianAsync("Alice", "1000000000001");
        var guardianB = await SeedGuardianAsync("Bob", "1000000000002");

        var linkA = new StudentGuardian { StudentId = student.Id, GuardianId = guardianA.Id, IsPrimary = true };
        var linkB = new StudentGuardian { StudentId = student.Id, GuardianId = guardianB.Id, IsPrimary = false };
        _db.StudentGuardians.AddRange(linkA, linkB);
        await _db.SaveChangesAsync();

        await _sut.SetPrimaryAsync(linkB.Id);

        var links = await _db.StudentGuardians.ToListAsync();
        Assert.False(links.Single(l => l.Id == linkA.Id).IsPrimary);
        Assert.True(links.Single(l => l.Id == linkB.Id).IsPrimary);
    }

    // ---------- Test 5: UpdateAsync rejects duplicate ID + writes audit on change ----------

    [Fact]
    public async Task UpdateAsync_DuplicateIdNumber_Throws_AndAuditOnChange()
    {
        var guardianA = await SeedGuardianAsync("Alice", "1000000000001");
        var guardianB = await SeedGuardianAsync("Bob", "1000000000002");

        // Try to set Bob's ID to Alice's — should throw
        var dtoDuplicate = new UpdateGuardianDto
        {
            Id = guardianB.Id,
            FullName = guardianB.FullName,
            IdNumber = "1000000000001", // Alice's
            PhoneNumber = guardianB.PhoneNumber,
            HasWhatsApp = guardianB.HasWhatsApp
        };

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _sut.UpdateAsync(dtoDuplicate, "user-123"));
        Assert.Contains("already exists", ex.Message);

        // No audit rows yet
        Assert.Empty(await _db.IdNumberChangeLogs.ToListAsync());

        // Now a valid change — audit row should appear
        var dtoValid = new UpdateGuardianDto
        {
            Id = guardianB.Id,
            FullName = guardianB.FullName,
            IdNumber = "1000000000099",
            PhoneNumber = guardianB.PhoneNumber,
            HasWhatsApp = guardianB.HasWhatsApp
        };

        await _sut.UpdateAsync(dtoValid, "user-123");

        var logs = await _db.IdNumberChangeLogs.ToListAsync();
        Assert.Single(logs);
        Assert.Equal("Guardian", logs[0].EntityType);
        Assert.Equal(guardianB.Id, logs[0].EntityId);
        Assert.Equal("1000000000002", logs[0].OldValue);
        Assert.Equal("1000000000099", logs[0].NewValue);
        Assert.Equal("user-123", logs[0].ChangedByUserId);
    }
}