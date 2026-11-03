using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Preschool.Application.DTOs.AcademicYears;
using Preschool.Application.Services;

namespace Preschool.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AcademicYearsController : Controller
{
    private readonly IAcademicYearService _yearService;

    public AcademicYearsController(IAcademicYearService yearService)
    {
        _yearService = yearService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await _yearService.GetAllAsync();
        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var year = await _yearService.GetByIdAsync(id);
        if (year is null) return NotFound();
        return View(year);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateAcademicYearDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateAcademicYearDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            var id = await _yearService.CreateAsync(dto);
            TempData["Info"] = "Academic year created. Activate it when ready.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var year = await _yearService.GetByIdAsync(id);
        if (year is null) return NotFound();

        var dto = new UpdateAcademicYearDto
        {
            Id = year.Id,
            Name = year.Name,
            StartDate = year.StartDate,
            EndDate = year.EndDate
        };
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateAcademicYearDto dto)
    {
        if (id != dto.Id) return BadRequest();
        if (!ModelState.IsValid) return View(dto);

        try
        {
            await _yearService.UpdateAsync(dto);
            TempData["Info"] = "Academic year updated.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        try
        {
            await _yearService.ActivateAsync(id);
            TempData["Info"] = "Academic year activated. Any previously active year is now inactive.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _yearService.DeleteAsync(id);
            TempData["Info"] = "Academic year deleted.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}