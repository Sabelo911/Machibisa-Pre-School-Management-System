using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Preschool.Application.DTOs.Students;
using Preschool.Application.Services;
using Preschool.Infrastructure.Identity;
using Preschool.Web.Models.Students;

namespace Preschool.Web.Controllers;

[Authorize(Roles = "Admin,Teacher")]
public class StudentsController : Controller
{
    private static readonly string[] AllowedPhotoExtensions = { ".jpg", ".jpeg", ".png" };
    private const long MaxPhotoSizeBytes = 2 * 1024 * 1024; // 2 MB

    private readonly IStudentService _studentService;
    private readonly IClassroomService _classroomService;
    private readonly IWebHostEnvironment _env;
    private readonly UserManager<ApplicationUser> _userManager;

    public StudentsController(
        IStudentService studentService,
        IClassroomService classroomService,
        IWebHostEnvironment env,
        UserManager<ApplicationUser> userManager)
    {
        _studentService = studentService;
        _classroomService = classroomService;
        _env = env;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        int page = 1, int pageSize = 20, string? search = null,
        int? classroomId = null, bool? incompleteOnly = null)
    {
        if (pageSize > 100) pageSize = 100;

        var (items, total) = await _studentService.GetPagedAsync(
            page, pageSize, search, classroomId, incompleteOnly);

        var classrooms = await _classroomService.GetAllAsync();

        var vm = new StudentIndexViewModel
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            Search = search,
            ClassroomId = classroomId,
            IncompleteOnly = incompleteOnly,
            ClassroomOptions = classrooms
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var student = await _studentService.GetByIdAsync(id);
        if (student is null) return NotFound();
        return View(student);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var classrooms = await _classroomService.GetAllAsync();
        if (classrooms.Count == 0)
        {
            TempData["Error"] = "Create a classroom first — students must belong to a classroom.";
            return RedirectToAction("Index", "Classrooms");
        }

        var vm = new CreateStudentViewModel { ClassroomOptions = classrooms };
        return View(vm);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateStudentViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.ClassroomOptions = await _classroomService.GetAllAsync();
            return View(vm);
        }

        try
        {
            var id = await _studentService.CreateAsync(vm.Student);
            TempData["Info"] = "Student created. Add guardian details next to complete the record.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            vm.ClassroomOptions = await _classroomService.GetAllAsync();
            return View(vm);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var student = await _studentService.GetByIdAsync(id);
        if (student is null) return NotFound();

        var vm = new UpdateStudentViewModel
        {
            Student = new UpdateStudentDto
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                DateOfBirth = student.DateOfBirth,
                Gender = student.Gender,
                Allergies = student.Allergies,
                MedicalNotes = student.MedicalNotes,
                ClassroomId = student.ClassroomId
            },
            ClassroomOptions = await _classroomService.GetAllAsync()
        };
        return View(vm);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateStudentViewModel vm)
    {
        if (id != vm.Student.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            vm.ClassroomOptions = await _classroomService.GetAllAsync();
            return View(vm);
        }

        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _studentService.UpdateAsync(vm.Student, userId);
            TempData["Info"] = "Student updated.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            vm.ClassroomOptions = await _classroomService.GetAllAsync();
            return View(vm);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _studentService.DeleteAsync(id);
        TempData["Info"] = "Student archived.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadPhoto(int id, IFormFile photo)
    {
        if (photo is null || photo.Length == 0)
        {
            TempData["Error"] = "No file selected.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (photo.Length > MaxPhotoSizeBytes)
        {
            TempData["Error"] = "Photo must be 2 MB or smaller.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
        if (!AllowedPhotoExtensions.Contains(ext))
        {
            TempData["Error"] = "Only .jpg, .jpeg, .png files are allowed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // Save under wwwroot/uploads/students/{id}/ with a random filename.
        var folder = Path.Combine(_env.WebRootPath, "uploads", "students", id.ToString());
        Directory.CreateDirectory(folder);
        var fileName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(folder, fileName);

        using (var stream = System.IO.File.Create(fullPath))
        {
            await photo.CopyToAsync(stream);
        }

        var relativeUrl = $"/uploads/students/{id}/{fileName}";
        await _studentService.SetPhotoAsync(id, relativeUrl);

        TempData["Info"] = "Photo uploaded.";
        return RedirectToAction(nameof(Details), new { id });
    }
}