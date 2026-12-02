using COMP2139.Data;
using COMP2139.Areas.ProjectManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace COMP2139.Areas.ProjectManagement.Controllers;

[Area("ProjectManagement")]
[Route("[area]/[controller]/[action]")]
[Route("/[controller]/[action]", Order = 1)]
public class ProjectTaskController(ApplicationDbContext context) : Controller
{
    private readonly ApplicationDbContext _context = context;

    [HttpGet]
    [HttpGet("/ProjectTask", Order = 1)]
    public IActionResult Index(int projectId)
    {
        var project = _context.Projects.Find(projectId);
        if (project is null) return NotFound();

        ViewData["ProjectId"] = projectId;
        ViewData["ProjectName"] = project.Name;
        return View(_context.ProjectTasks.Where(task => task.ProjectId == projectId)
            .OrderBy(task => task.ProjectTaskId).ToList());
    }

    [HttpGet]
    public IActionResult Search(int? projectId, string? searchString)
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
            var project = _context.Projects.Find(id);
            if (project is null) return NotFound();
            ViewData["ProjectName"] = project.Name;
            tasks = tasks.Where(task => task.ProjectId == id);
        }

        ViewBag.SearchString = term;
        ViewData["IsSearch"] = true;
        ViewData["ProjectId"] = projectId;
        return View("Index", tasks.OrderBy(task => task.ProjectTaskId).ToList());
    }

    [HttpGet("{id:int:min(1)}")]
    public IActionResult Details(int id)
    {
        var task = GetTask(id);
        return task is null ? NotFound() : View(task);
    }

    [HttpGet]
    public IActionResult Create(int projectId)
    {
        if (!_context.Projects.Any(project => project.ProjectId == projectId)) return NotFound();

        return View(new ProjectTask { ProjectId = projectId, Title = "", Description = "" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("ProjectId,Title,Description")] ProjectTask task)
    {
        if (!_context.Projects.Any(project => project.ProjectId == task.ProjectId)) return NotFound();
        if (!ModelState.IsValid) return View(task);

        _context.ProjectTasks.Add(task);
        _context.SaveChanges();
        TempData["Success"] = "Task added successfully.";
        return RedirectToAction(nameof(Index), new { projectId = task.ProjectId });
    }

    [HttpGet("{id:int:min(1)}")]
    public IActionResult Edit(int id)
    {
        var task = GetTask(id);
        return task is null ? NotFound() : View(task);
    }

    [HttpPost("{id:int:min(1)}")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("ProjectTaskId,Title,Description")] ProjectTask input)
    {
        if (id != input.ProjectTaskId) return NotFound();
        var task = GetTask(id);
        if (task is null) return NotFound();
        input.ProjectId = task.ProjectId;
        if (!ModelState.IsValid) return View(input);

        task.Title = input.Title;
        task.Description = input.Description;
        _context.SaveChanges();
        TempData["Success"] = "Task updated successfully.";
        return RedirectToAction(nameof(Index), new { projectId = task.ProjectId });
    }

    [HttpGet("{id:int:min(1)}")]
    public IActionResult Delete(int id)
    {
        var task = GetTask(id);
        return task is null ? NotFound() : View(task);
    }

    [HttpPost("{id:int:min(1)}"), ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var task = GetTask(id);
        if (task is null) return NotFound();

        _context.ProjectTasks.Remove(task);
        _context.SaveChanges();
        TempData["Success"] = "Task deleted successfully.";
        return RedirectToAction(nameof(Index), new { projectId = task.ProjectId });
    }

    private ProjectTask? GetTask(int id) =>
        _context.ProjectTasks.Include(task => task.Project).FirstOrDefault(task => task.ProjectTaskId == id);
}
