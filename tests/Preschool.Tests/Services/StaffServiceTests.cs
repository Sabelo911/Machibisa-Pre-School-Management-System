using Microsoft.EntityFrameworkCore;
using Preschool.Application.DTOs.Staff;
using Preschool.Application.Services;
using Preschool.Core.Entities;
using Preschool.Infrastructure.Data;
using Preschool.Infrastructure.Repositories;

namespace Preschool.Tests.Services;

public class StaffServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly StaffService _sut;

    public StaffServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _sut = new StaffService(new GenericRepository<Staff>(_db));
    }

    public void Dispose() => _db.Dispose();

    // ---------- Helper ----------
    private async Task SeedStaffAsync(params Staff[] staff)
    {
        _db.Staff.AddRange(staff);
        await _db.SaveChangesAsync();
    }

    private static Staff MakeStaff(
        string first = "Jane",
        string last = "Dlamini",
        string role = "Teacher",
        string email = "jane@preschool.local",
        bool isActive = true) => new()
    {
        FirstName = first,
        LastName = last,
        Role = role,
        Email = email,
        PhoneNumber = "0821234567",
        HireDate = new DateTime(2024, 1, 15),
        Salary = 15000m,
        IsActive = isActive
    };

    // ---------- Test 1 ----------
    [Fact]
    public async Task GetPagedAsync_PageBelowOne_ClampsToOne()
    {
        await SeedStaffAsync(MakeStaff(first: "A"), MakeStaff(first: "B", email: "b@x"));

        var (items, _) = await _sut.GetPagedAsync(page: 0, pageSize: 1, search: null, role: null, isActive: null);

        Assert.Single(items);
        Assert.Equal("A", items[0].FirstName); // first page of ordered result
    }

    // ---------- Test 2 ----------
    [Fact]
    public async Task GetPagedAsync_PageSizeBelowOne_DefaultsTo20()
    {
        // Seed 25 staff — if PageSize defaults to 20 we should get 20 back.
        var staff = Enumerable.Range(1, 25)
            .Select(i => MakeStaff(first: $"S{i:D2}", email: $"s{i}@x"))
            .ToArray();
        await SeedStaffAsync(staff);

        var (items, total) = await _sut.GetPagedAsync(page: 1, pageSize: 0, search: null, role: null, isActive: null);

        Assert.Equal(25, total);
        Assert.Equal(20, items.Count);
    }

    // ---------- Test 3 ----------
    [Fact]
    public async Task GetPagedAsync_WithSearch_FiltersByFirstLastNameOrEmail()
    {
        await SeedStaffAsync(
            MakeStaff(first: "Jane", last: "Dlamini", email: "jane@preschool.local"),
            MakeStaff(first: "Sipho", last: "Nkosi", email: "sipho@preschool.local"),
            MakeStaff(first: "Thabo", last: "Mokoena", email: "thabo@preschool.local"));

        var byFirstName = await _sut.GetPagedAsync(1, 20, "Jane", null, null);
        var byLastName = await _sut.GetPagedAsync(1, 20, "Nkosi", null, null);
        var byEmail = await _sut.GetPagedAsync(1, 20, "thabo@", null, null);

        Assert.Single(byFirstName.Items);
        Assert.Equal("Jane", byFirstName.Items[0].FirstName);
        Assert.Single(byLastName.Items);
        Assert.Equal("Nkosi", byLastName.Items[0].LastName);
        Assert.Single(byEmail.Items);
        Assert.Equal("Thabo", byEmail.Items[0].FirstName);
    }

    // ---------- Test 4 ----------
    [Fact]
    public async Task GetPagedAsync_WithIsActiveFilter_ReturnsOnlyMatchingRows()
    {
        await SeedStaffAsync(
            MakeStaff(first: "Active1", email: "a1@x", isActive: true),
            MakeStaff(first: "Active2", email: "a2@x", isActive: true),
            MakeStaff(first: "Inactive1", email: "i1@x", isActive: false));

        var active = await _sut.GetPagedAsync(1, 20, null, null, isActive: true);
        var inactive = await _sut.GetPagedAsync(1, 20, null, null, isActive: false);
        var all = await _sut.GetPagedAsync(1, 20, null, null, isActive: null);

        Assert.Equal(2, active.TotalCount);
        Assert.Equal(1, inactive.TotalCount);
        Assert.Equal(3, all.TotalCount);
    }

    // ---------- Test 5 ----------
    [Fact]
    public async Task CreateAsync_TrimsWhitespace()
    {
        var dto = new CreateStaffDto
        {
            FirstName = "  Jane  ",
            LastName = "  Dlamini ",
            Role = " Teacher ",
            Email = "  jane@preschool.local  ",
            PhoneNumber = " 0821234567 ",
            HireDate = new DateTime(2024, 1, 15, 14, 23, 11), // with time — should strip to date
            Salary = 15000m,
            IsActive = true
        };

        var id = await _sut.CreateAsync(dto);
        var saved = await _db.Staff.FindAsync(id);

        Assert.NotNull(saved);
        Assert.Equal("Jane", saved!.FirstName);
        Assert.Equal("Dlamini", saved.LastName);
        Assert.Equal("Teacher", saved.Role);
        Assert.Equal("jane@preschool.local", saved.Email);
        Assert.Equal("0821234567", saved.PhoneNumber);
        Assert.Equal(new DateTime(2024, 1, 15), saved.HireDate);
    }

    // ---------- Test 6 ----------
    [Fact]
    public async Task UpdateAsync_UnknownId_ThrowsInvalidOperationException()
    {
        var dto = new UpdateStaffDto
        {
            Id = 9999,
            FirstName = "Nobody",
            LastName = "Exists",
            Role = "Teacher",
            Email = "nobody@x",
            PhoneNumber = "0",
            HireDate = DateTime.UtcNow.Date,
            Salary = 1m,
            IsActive = true
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.UpdateAsync(dto));
    }
}