using Microsoft.EntityFrameworkCore;
using Preschool.Application.DTOs.Students;
using Preschool.Application.Services;
using Preschool.Core.Entities;
using Preschool.Infrastructure.Data;
using Preschool.Infrastructure.Repositories;

namespace Preschool.Tests.Services;

public class StudentServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly StudentService _sut;

    public StudentServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _sut = new StudentService(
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

    private static Student MakeStudent(
        int classroomId,
        string first = "Thabo",
        string last = "Mokoena",
        string cert = "2022031500012",
        bool isDeleted = false) => new()
        {
            FirstName = first,
            LastName = last,
            BirthCertificateNumber = cert,
            DateOfBirth = new DateTime(2022, 3, 15),
            ClassroomId = classroomId,
            IsDeleted = isDeleted
        };

    // ---------- Test 1: paging clamps ----------

    [Fact]
    public async Task GetPagedAsync_PageAndPageSizeClamp()
    {
        var classroom = await SeedClassroomAsync();
        for (int i = 1; i <= 25; i++)
        {
            _db.Students.Add(MakeStudent(
                classroom.Id,
                first: $"S{i:D2}",
                last: "Test",
                cert: $"{i:D13}")); // 13-digit unique cert
        }
        await _db.SaveChangesAsync();

        var (items, total) = await _sut.GetPagedAsync(
            page: 0, pageSize: 0, search: null, classroomId: null, incompleteOnly: null);

        Assert.Equal(25, total);
        Assert.Equal(20, items.Count); // pageSize 0 → 20 default
    }

    // ---------- Test 2: search + classroom filter ----------

    [Fact]
    public async Task GetPagedAsync_FiltersBySearchAndClassroom()
    {
        var classroomA = await SeedClassroomAsync("Sunflowers");
        var classroomB = await SeedClassroomAsync("Bluebells");

        _db.Students.AddRange(
            MakeStudent(classroomA.Id, first: "Thabo", last: "Mokoena", cert: "1000000000001"),
            MakeStudent(classroomA.Id, first: "Lerato", last: "Mokoena", cert: "1000000000002"),
            MakeStudent(classroomB.Id, first: "Thabo", last: "Nkosi", cert: "1000000000003"));
        await _db.SaveChangesAsync();

        var (byClassroom, _) = await _sut.GetPagedAsync(
            page: 1, pageSize: 20, search: null, classroomId: classroomA.Id, incompleteOnly: null);

        var (bySearch, _) = await _sut.GetPagedAsync(
            page: 1, pageSize: 20, search: "Nkosi", classroomId: null, incompleteOnly: null);

        var (combined, _) = await _sut.GetPagedAsync(
            page: 1, pageSize: 20, search: "Thabo", classroomId: classroomA.Id, incompleteOnly: null);

        Assert.Equal(2, byClassroom.Count);
        Assert.Single(bySearch);
        Assert.Equal("Nkosi", bySearch[0].LastName);
        Assert.Single(combined); // Thabo in Sunflowers only
    }

    // ---------- Test 3: create rejects duplicate cert (active) ----------

    [Fact]
    public async Task CreateAsync_DuplicateCertNumber_Throws()
    {
        var classroom = await SeedClassroomAsync();
        _db.Students.Add(MakeStudent(classroom.Id, cert: "1234567890123"));
        await _db.SaveChangesAsync();

        var dto = new CreateStudentDto
        {
            FirstName = "New",
            LastName = "Student",
            BirthCertificateNumber = "1234567890123",
            DateOfBirth = new DateTime(2022, 1, 1),
            ClassroomId = classroom.Id
        };

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.CreateAsync(dto));
        Assert.Contains("already exists", ex.Message);
    }

    // ---------- Test 4: create rejects duplicate cert even when original is soft-deleted ----------

    [Fact]
    public async Task CreateAsync_DuplicateCertNumberOnArchivedStudent_Throws()
    {
        var classroom = await SeedClassroomAsync();
        // Soft-deleted student with this cert
        _db.Students.Add(MakeStudent(classroom.Id, cert: "9999999999999", isDeleted: true));
        await _db.SaveChangesAsync();

        var dto = new CreateStudentDto
        {
            FirstName = "New",
            LastName = "Student",
            BirthCertificateNumber = "9999999999999",
            DateOfBirth = new DateTime(2022, 1, 1),
            ClassroomId = classroom.Id
        };

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.CreateAsync(dto));
        Assert.Contains("already exists", ex.Message);
    }

    // ---------- Test 5: update writes audit row on cert change only ----------

    [Fact]
    public async Task UpdateAsync_WritesAuditOnlyWhenCertNumberChanges()
    {
        var classroom = await SeedClassroomAsync();
        var student = MakeStudent(classroom.Id, cert: "1111111111111");
        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        // Update 1: change cert number → audit row written
        var dto1 = new UpdateStudentDto
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            BirthCertificateNumber = "2222222222222",
            DateOfBirth = student.DateOfBirth,
            ClassroomId = classroom.Id
        };
        await _sut.UpdateAsync(dto1, "user-123");

        var logsAfterChange = await _db.IdNumberChangeLogs
            .Where(l => l.EntityType == "Student" && l.EntityId == student.Id)
            .ToListAsync();

        Assert.Single(logsAfterChange);
        Assert.Equal("1111111111111", logsAfterChange[0].OldValue);
        Assert.Equal("2222222222222", logsAfterChange[0].NewValue);
        Assert.Equal("user-123", logsAfterChange[0].ChangedByUserId);

        // Update 2: change only first name → no new audit row
        var dto2 = new UpdateStudentDto
        {
            Id = student.Id,
            FirstName = "Renamed",
            LastName = student.LastName,
            BirthCertificateNumber = "2222222222222", // unchanged
            DateOfBirth = student.DateOfBirth,
            ClassroomId = classroom.Id
        };
        await _sut.UpdateAsync(dto2, "user-123");

        var logsAfterNameChange = await _db.IdNumberChangeLogs
            .Where(l => l.EntityType == "Student" && l.EntityId == student.Id)
            .ToListAsync();

        Assert.Single(logsAfterNameChange); // still 1, not 2
    }
}