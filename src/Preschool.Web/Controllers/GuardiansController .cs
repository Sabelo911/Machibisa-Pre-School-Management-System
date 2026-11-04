using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Preschool.Application.DTOs.Guardians;
using Preschool.Application.Services;
using Preschool.Web.Models.Guardians;

namespace Preschool.Web.Controllers;

[Authorize(Roles = "Admin,Teacher")]
public class GuardiansController : Controller
{
    private readonly IGuardianService _guardianService;
    private readonly IStudentService _studentService;

    public GuardiansController(
        IGuardianService guardianService,
        IStudentService studentService)
    {
        _guardianService = guardianService;
        _studentService = studentService;
    }

    // ----- Per-student guardian list -----

    [HttpGet]
    public async Task<IActionResult> Index(int studentId)
    {
        var student = await _studentService.GetByIdAsync(studentId);
        if (student is null) return NotFound();

        var guardians = await _guardianService.GetGuardiansForStudentAsync(studentId);

        var vm = new GuardianIndexViewModel
        {
            Student = student,
            Guardians = guardians
        };
        return View(vm);
    }

    // ----- Global guardian list -----

    [HttpGet]
    public async Task<IActionResult> All(string? search)
    {
        var items = await _guardianService.GetAllAsync(search);
        var vm = new GuardianListViewModel { Items = items, Search = search };
        return View(vm);
    }

    // ----- Guardian details (person + children) -----

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var guardian = await _guardianService.GetByIdAsync(id);
        if (guardian is null) return NotFound();

        var students = await _guardianService.GetStudentsForGuardianAsync(id);

        ViewBag.Students = students;
        return View(guardian);
    }

    // ----- Create (add guardian for a student) -----

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create(int studentId)
    {
        var student = await _studentService.GetByIdAsync(studentId);
        if (student is null) return NotFound();

        var vm = new CreateGuardianFormViewModel
        {
            StudentId = studentId,
            Student = student,
            IsPrimary = true // sensible default — first guardian is primary
        };
        return View(vm);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateGuardianFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Student = await _studentService.GetByIdAsync(vm.StudentId);
            return View(vm);
        }

        try
        {
            await _guardianService.CreateAndLinkAsync(
                vm.Guardian, vm.StudentId, vm.IsPrimary, vm.RelationshipToStudent);
            TempData["Info"] = "Guardian added and linked to student.";
            return RedirectToAction(nameof(Index), new { studentId = vm.StudentId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            vm.Student = await _studentService.GetByIdAsync(vm.StudentId);
            return View(vm);
        }
    }

    // ----- Edit (guardian person) -----

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var guardian = await _guardianService.GetByIdAsync(id);
        if (guardian is null) return NotFound();

        var dto = new UpdateGuardianDto
        {
            Id = guardian.Id,
            FullName = guardian.FullName,
            IdNumber = guardian.IdNumber,
            PhoneNumber = guardian.PhoneNumber,
            HasWhatsApp = guardian.HasWhatsApp,
            Email = guardian.Email,
            Address = guardian.Address
        };
        return View(dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateGuardianDto dto)
    {
        if (id != dto.Id) return BadRequest();
        if (!ModelState.IsValid) return View(dto);

        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _guardianService.UpdateAsync(dto, userId);
            TempData["Info"] = "Guardian updated.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }

    // ----- Delete guardian person -----

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _guardianService.DeleteAsync(id);
            TempData["Info"] = "Guardian deleted.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(All));
    }

    // ----- Link existing guardian to a student -----

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Link(int studentId)
    {
        var student = await _studentService.GetByIdAsync(studentId);
        if (student is null) return NotFound();

        var vm = new LinkGuardianViewModel
        {
            StudentId = studentId,
            Student = student,
            IsPrimary = true
        };
        // Populate list of potential guardians
        ViewBag.AllGuardians = await _guardianService.GetAllAsync(null);
        return View(vm);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Link(LinkGuardianViewModel vm)
    {
        if (vm.GuardianId <= 0)
            ModelState.AddModelError(nameof(vm.GuardianId), "Select a guardian to link.");

        if (!ModelState.IsValid)
        {
            vm.Student = await _studentService.GetByIdAsync(vm.StudentId);
            ViewBag.AllGuardians = await _guardianService.GetAllAsync(null);
            return View(vm);
        }

        try
        {
            var dto = new CreateGuardianLinkDto
            {
                StudentId = vm.StudentId,
                GuardianId = vm.GuardianId,
                IsPrimary = vm.IsPrimary,
                RelationshipToStudent = vm.RelationshipToStudent
            };
            await _guardianService.LinkExistingAsync(dto);
            TempData["Info"] = "Guardian linked to student.";
            return RedirectToAction(nameof(Index), new { studentId = vm.StudentId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            vm.Student = await _studentService.GetByIdAsync(vm.StudentId);
            ViewBag.AllGuardians = await _guardianService.GetAllAsync(null);
            return View(vm);
        }
    }

    // ----- Unlink guardian from a student -----

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unlink(int linkId, int studentId)
    {
        try
        {
            await _guardianService.UnlinkAsync(linkId);
            TempData["Info"] = "Guardian unlinked from student.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index), new { studentId });
    }

    // ----- Set primary guardian -----

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPrimary(int linkId, int studentId)
    {
        try
        {
            await _guardianService.SetPrimaryAsync(linkId);
            TempData["Info"] = "Primary contact updated.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index), new { studentId });
    }
}