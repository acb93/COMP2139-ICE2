using COMP2139.Data;
using COMP2139.Areas.ProjectManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace COMP2139.Areas.ProjectManagement.Controllers;

[Area("ProjectManagement")]
[Route("[area]/[controller]/[action]")]
[Route("/[controller]/[action]", Order = 1)]
public class ProjectController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProjectController(ApplicationDbContext context)
    {
        _context = context;
    }

    // get the project list
    [HttpGet]
    [HttpGet("/Project", Order = 1)]
    public IActionResult Index()
    {
        var projects = _context.Projects.AsNoTracking().Include(project => project.Tasks)
            .OrderBy(project => project.ProjectId).ToList();
        return View(projects);
    }

    [HttpGet("{searchString?}")]
    public IActionResult Search([FromRoute] string? searchString, [FromQuery(Name = "q")] string? query)
    {
        var term = (query ?? searchString)?.Trim();
        if (string.IsNullOrWhiteSpace(term)) return RedirectToAction(nameof(Index));

        ViewBag.SearchString = term;
        ViewData["IsSearch"] = true;
        var normalized = term.ToLowerInvariant();
        var projects = _context.Projects.AsNoTracking().Include(project => project.Tasks)
            .Where(project => project.Name.ToLower().Contains(normalized) ||
                              project.Description.ToLower().Contains(normalized))
            .OrderBy(project => project.ProjectId)
            .ToList();
        return View("Index", projects);
    }

    [HttpGet("{id:int:min(1)}")]
    public IActionResult Details(int? id)
    {
        if(id == null) return NotFound();
        var project = _context.Projects.AsNoTracking().Include(item => item.Tasks)
            .FirstOrDefault(item => item.ProjectId == id.Value);
        return project == null ? NotFound() : View(project);
    }

    [HttpGet]
    public IActionResult Create() => View(new Project { StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(1), Status = "New" });

    // save the new project
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name,Description,StartDate,EndDate,Status")] Project project)
    {
        ValidateDates(project);
        if(!ModelState.IsValid) return View(project);

        project.StartDate = ToUtc(project.StartDate);
        project.EndDate = ToUtc(project.EndDate);
        _context.Projects.Add(project);
        _context.SaveChanges();

        TempData["Success"] = "Project added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:int:min(1)}")]
    public IActionResult Edit(int? id)
    {
        if(id == null) return NotFound();
        var project = _context.Projects.FirstOrDefault(p => p.ProjectId == id.Value);
        return project == null ? NotFound() : View(project);
    }

    [HttpPost("{id:int:min(1)}")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("ProjectId,Name,Description,StartDate,EndDate,Status")] Project input)
    {
        if (id != input.ProjectId) return NotFound();
        ValidateDates(input);
        if (!ModelState.IsValid) return View(input);

        var existing = _context.Projects.FirstOrDefault(p => p.ProjectId == id);
        if(existing == null) return NotFound();

        // update the fields from the form
        existing.Name = input.Name;
        existing.Description = input.Description;
        existing.StartDate = ToUtc(input.StartDate);
        existing.EndDate = ToUtc(input.EndDate);
        existing.Status = input.Status;

        _context.SaveChanges();
        TempData["Success"] = "Project updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:int:min(1)}")]
    public IActionResult Delete(int? id)
    {
        if(id == null) return NotFound();
        var project = _context.Projects.FirstOrDefault(p => p.ProjectId == id.Value);
        return project == null ? NotFound() : View(project);
    }

    [HttpPost("{id:int:min(1)}"), ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var project = _context.Projects.FirstOrDefault(p => p.ProjectId == id);
        if(project == null) return NotFound();

        _context.Projects.Remove(project);
        _context.SaveChanges();
        TempData["Success"] = "Project deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    // These inputs are calendar dates. Preserve the day while giving PostgreSQL a UTC value.
    private static DateTime? ToUtc(DateTime? date) =>
        date is { } value ? DateTime.SpecifyKind(value.Date, DateTimeKind.Utc) : null;

    private void ValidateDates(Project project)
    {
        if(project.StartDate.HasValue && project.EndDate.HasValue &&
            project.EndDate.Value < project.StartDate.Value)
        {
            ModelState.AddModelError(nameof(Project.EndDate),
                "End Date must be on or after Start Date.");
        }
    }
}
