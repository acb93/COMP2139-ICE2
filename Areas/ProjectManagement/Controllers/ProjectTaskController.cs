using COMP2139.Data;
using COMP2139.Areas.ProjectManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace COMP2139.Areas.ProjectManagement.Controllers;

[Area("ProjectManagement")]
[Route("[area]/[controller]/[action]")]
[Route("/[controller]/[action]", Order = 1)]
public class ProjectTaskController(ApplicationDbContext context, ILogger<ProjectTaskController> logger) : Controller
{
    private readonly ApplicationDbContext _context = context;
    private readonly ILogger<ProjectTaskController> _logger = logger;

    [HttpGet]
    [HttpGet("/ProjectTask", Order = 1)]
    public async Task<IActionResult> Index(int projectId)
    {
        var project = await _context.Projects.FindAsync([projectId], HttpContext.RequestAborted);
        if (project is null) return NotFound();

        ViewData["ProjectId"] = projectId;
        ViewData["ProjectName"] = project.Name;
        _logger.LogInformation("Getting all tasks for project {ProjectId}.", projectId);
        return View(await _context.ProjectTasks.AsNoTracking().Where(task => task.ProjectId == projectId)
            .OrderBy(task => task.ProjectTaskId).ToListAsync(HttpContext.RequestAborted));
    }

    [HttpGet]
    public async Task<IActionResult> Search(int? projectId, string? searchString)
    {
        var term = searchString?.Trim();
        if (string.IsNullOrWhiteSpace(term))
        {
            return projectId.HasValue
                ? RedirectToAction(nameof(Index), new { projectId })
                : RedirectToAction("Index", "Project");
        }

        var normalized = term.ToLowerInvariant();
        var tasks = _context.ProjectTasks.AsNoTracking()
            .Where(task => task.Title.ToLower().Contains(normalized) ||
                           task.Description.ToLower().Contains(normalized));
        if (projectId is int id)
        {
            var project = await _context.Projects.FindAsync([id], HttpContext.RequestAborted);
            if (project is null) return NotFound();
            ViewData["ProjectName"] = project.Name;
            tasks = tasks.Where(task => task.ProjectId == id);
        }

        ViewBag.SearchString = term;
        ViewData["IsSearch"] = true;
        ViewData["ProjectId"] = projectId;
        return View("Index", await tasks.OrderBy(task => task.ProjectTaskId).ToListAsync(HttpContext.RequestAborted));
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> Details(int id)
    {
        var task = await GetTaskAsync(id);
        return task is null ? NotFound() : View(task);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int projectId)
    {
        if (!await ProjectExistsAsync(projectId)) return NotFound();

        return View(new ProjectTask { ProjectId = projectId, Title = "", Description = "" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ProjectId,Title,Description")] ProjectTask task)
    {
        if (!await ProjectExistsAsync(task.ProjectId)) return NotFound();
        if (!ModelState.IsValid) return View(task);

        await _context.ProjectTasks.AddAsync(task, HttpContext.RequestAborted);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Task {TaskId} added to project {ProjectId}.", task.ProjectTaskId, task.ProjectId);
        TempData["Success"] = "Task added successfully.";
        return RedirectToAction(nameof(Index), new { projectId = task.ProjectId });
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await GetTaskAsync(id);
        return task is null ? NotFound() : View(task);
    }

    [HttpPost("{id:int:min(1)}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ProjectTaskId,Title,Description")] ProjectTask input)
    {
        if (id != input.ProjectTaskId) return NotFound();
        var task = await GetTaskAsync(id);
        if (task is null) return NotFound();
        input.ProjectId = task.ProjectId;
        if (!ModelState.IsValid) return View(input);

        task.Title = input.Title;
        task.Description = input.Description;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        TempData["Success"] = "Task updated successfully.";
        return RedirectToAction(nameof(Index), new { projectId = task.ProjectId });
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await GetTaskAsync(id);
        return task is null ? NotFound() : View(task);
    }

    [HttpPost("{id:int:min(1)}"), ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var task = await GetTaskAsync(id);
        if (task is null) return NotFound();

        _context.ProjectTasks.Remove(task);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        _logger.LogInformation("Task {TaskId} deleted from project {ProjectId}.", id, task.ProjectId);
        TempData["Success"] = "Task deleted successfully.";
        return RedirectToAction(nameof(Index), new { projectId = task.ProjectId });
    }

    private Task<ProjectTask?> GetTaskAsync(int id) =>
        _context.ProjectTasks.Include(task => task.Project)
            .FirstOrDefaultAsync(task => task.ProjectTaskId == id, HttpContext.RequestAborted);

    private Task<bool> ProjectExistsAsync(int projectId) =>
        _context.Projects.AnyAsync(project => project.ProjectId == projectId, HttpContext.RequestAborted);
}
