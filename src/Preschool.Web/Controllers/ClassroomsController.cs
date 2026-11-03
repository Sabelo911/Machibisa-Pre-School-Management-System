using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Preschool.Application.DTOs.Classrooms;
using Preschool.Application.Services;
using Preschool.Web.Models.Classrooms;

namespace Preschool.Web.Controllers;

[Authorize(Roles = "Admin,Teacher")]
public class ClassroomsController : Controller
{
    private readonly IClassroomService _classroomService;

    public ClassroomsController(IClassroomService classroomService)
    {
        _classroomService = classroomService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await _classroomService.GetAllAsync();
        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var classroom = await _classroomService.GetByIdAsync(id);
        if (classroom is null) return NotFound();
        return View(classroom);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var vm = new CreateClassroomViewModel
        {
            Classroom = new CreateClassroomDto(),
            AvailableTeachers = await _classroomService.GetAvailableTeachersAsync()
        };
        return View(vm);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateClassroomViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.AvailableTeachers = await _classroomService.GetAvailableTeachersAsync();
            return View(vm);
        }

        var id = await _classroomService.CreateAsync(vm.Classroom);
        TempData["Info"] = "Classroom created.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var classroom = await _classroomService.GetByIdAsync(id);
        if (classroom is null) return NotFound();

        var vm = new UpdateClassroomViewModel
        {
            Classroom = new UpdateClassroomDto
            {
                Id = classroom.Id,
                Name = classroom.Name,
                AgeGroup = classroom.AgeGroup,
                Capacity = classroom.Capacity,
                TeacherId = classroom.TeacherId
            },
            AvailableTeachers = await _classroomService.GetAvailableTeachersAsync()
        };
        return View(vm);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateClassroomViewModel vm)
    {
        if (id != vm.Classroom.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            vm.AvailableTeachers = await _classroomService.GetAvailableTeachersAsync();
            return View(vm);
        }

        try
        {
            await _classroomService.UpdateAsync(vm.Classroom);
            TempData["Info"] = "Classroom updated.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            vm.AvailableTeachers = await _classroomService.GetAvailableTeachersAsync();
            return View(vm);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _classroomService.DeleteAsync(id);
            TempData["Info"] = "Classroom deleted.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}