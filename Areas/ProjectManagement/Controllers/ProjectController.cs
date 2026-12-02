using COMP2139.Data;
using COMP2139.Areas.ProjectManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.OutputCaching;

namespace COMP2139.Areas.ProjectManagement.Controllers;

[Area("ProjectManagement")]
[Route("[area]/[controller]/[action]")]
[Route("/[controller]/[action]", Order = 1)]
public class ProjectController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProjectController> _logger;
    private readonly IOutputCacheStore _outputCache;

    public ProjectController(ApplicationDbContext context, ILogger<ProjectController> logger, IOutputCacheStore outputCache)
    {
        _context = context;
        _logger = logger;
        _outputCache = outputCache;
    }

    // get the project list
    [HttpGet]
    [HttpGet("/Project", Order = 1)]
    public async Task<IActionResult> Index()
    {
        _logger.LogInformation("Getting all projects.");
        var projects = await _context.Projects.AsNoTracking().Include(project => project.Tasks)
            .OrderBy(project => project.ProjectId).ToListAsync(HttpContext.RequestAborted);
        return View(projects);
    }

    [HttpGet("{searchString?}")]
    public async Task<IActionResult> Search([FromRoute] string? searchString, [FromQuery(Name = "q")] string? query)
    {
        var term = (query ?? searchString)?.Trim();
        if (string.IsNullOrWhiteSpace(term)) return RedirectToAction(nameof(Index));

        ViewBag.SearchString = term;
        ViewData["IsSearch"] = true;
        var normalized = term.ToLowerInvariant();
        var projects = await _context.Projects.AsNoTracking().Include(project => project.Tasks)
            .Where(project => project.Name.ToLower().Contains(normalized) ||
                              project.Description.ToLower().Contains(normalized))
            .OrderBy(project => project.ProjectId)
            .ToListAsync(HttpContext.RequestAborted);
        return View("Index", projects);
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var project = await _context.Projects.AsNoTracking().Include(item => item.Tasks)
            .FirstOrDefaultAsync(item => item.ProjectId == id.Value, HttpContext.RequestAborted);
        return project is null ? NotFound() : View(project);
    }

    [HttpGet]
    public IActionResult Create() => View(new Project { StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(1), Status = "New" });

    // save the new project
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,StartDate,EndDate,Status")] Project project)
    {
        ValidateDates(project);
        if (!ModelState.IsValid) return View(project);

        project.StartDate = ToUtc(project.StartDate);
        project.EndDate = ToUtc(project.EndDate);
        await _context.Projects.AddAsync(project, HttpContext.RequestAborted);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Project added with ID {ProjectId}.", project.ProjectId);
        TempData["Success"] = "Project added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var project = await _context.Projects.FindAsync([id.Value], HttpContext.RequestAborted);
        return project is null ? NotFound() : View(project);
    }

    [HttpPost("{id:int:min(1)}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ProjectId,Name,Description,StartDate,EndDate,Status")] Project input)
    {
        if (id != input.ProjectId) return NotFound();
        ValidateDates(input);
        if (!ModelState.IsValid) return View(input);

        var existing = await _context.Projects.FindAsync([id], HttpContext.RequestAborted);
        if (existing is null) return NotFound();

        // update the fields from the form
        existing.Name = input.Name;
        existing.Description = input.Description;
        existing.StartDate = ToUtc(input.StartDate);
        existing.EndDate = ToUtc(input.EndDate);
        existing.Status = input.Status;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        TempData["Success"] = "Project updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var project = await _context.Projects.FindAsync([id.Value], HttpContext.RequestAborted);
        return project is null ? NotFound() : View(project);
    }

    [HttpPost("{id:int:min(1)}"), ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var project = await _context.Projects.FindAsync([id], HttpContext.RequestAborted);
        if (project is null) return NotFound();

        _context.Projects.Remove(project);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        await _outputCache.EvictByTagAsync("project-comments", CancellationToken.None);
        _logger.LogInformation("Project {ProjectId} deleted.", id);
        TempData["Success"] = "Project deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    // These inputs are calendar dates. Preserve the day while giving PostgreSQL a UTC value.
    private static DateTime? ToUtc(DateTime? date) =>
        date is { } value ? DateTime.SpecifyKind(value.Date, DateTimeKind.Utc) : null;

    private void ValidateDates(Project project)
    {
        if (project.StartDate.HasValue && project.EndDate.HasValue &&
            project.EndDate.Value < project.StartDate.Value)
        {
            ModelState.AddModelError(nameof(Project.EndDate),
                "End Date must be on or after Start Date.");
        }
    }
}
