using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Preschool.Application.DTOs.Staff;
using Preschool.Application.Services;
using Preschool.Web.Models.Staff;

namespace Preschool.Web.Controllers;

[Authorize(Roles = "Admin")]
public class StaffController : Controller
{
    private readonly IStaffService _staffService;

    public StaffController(IStaffService staffService)
    {
        _staffService = staffService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        int page = 1, int pageSize = 20, string? search = null,
        string? role = null, bool? isActive = null)
    {
        if (pageSize > 100) pageSize = 100;

        var (items, total) = await _staffService.GetPagedAsync(page, pageSize, search, role, isActive);
        var roles = await _staffService.GetDistinctRolesAsync();

        var vm = new StaffIndexViewModel
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            Search = search,
            Role = role,
            IsActive = isActive,
            RoleOptions = roles
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var staff = await _staffService.GetByIdAsync(id);
        if (staff is null) return NotFound();
        return View(staff);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateStaffDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateStaffDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var id = await _staffService.CreateAsync(dto);
        TempData["Info"] = "Staff member created.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var staff = await _staffService.GetByIdAsync(id);
        if (staff is null) return NotFound();

        var dto = new UpdateStaffDto
        {
            Id = staff.Id,
            FirstName = staff.FirstName,
            LastName = staff.LastName,
            Role = staff.Role,
            Email = staff.Email,
            PhoneNumber = staff.PhoneNumber,
            HireDate = staff.HireDate,
            Salary = staff.Salary,
            IsActive = staff.IsActive
        };
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateStaffDto dto)
    {
        if (id != dto.Id) return BadRequest();
        if (!ModelState.IsValid) return View(dto);

        try
        {
            await _staffService.UpdateAsync(dto);
            TempData["Info"] = "Staff member updated.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        try
        {
            await _staffService.DeactivateAsync(id);
            TempData["Info"] = "Staff member deactivated.";
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _staffService.DeleteAsync(id);
        TempData["Info"] = "Staff member deleted.";
        return RedirectToAction(nameof(Index));
    }
}