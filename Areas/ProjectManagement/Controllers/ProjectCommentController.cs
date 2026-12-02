using COMP2139.Areas.ProjectManagement.Models;
using COMP2139.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace COMP2139.Areas.ProjectManagement.Controllers;

[Area("ProjectManagement")]
[Route("[area]/[controller]/[action]")]
public class ProjectCommentController(ApplicationDbContext context, IOutputCacheStore outputCache) : Controller
{
    [HttpGet]
    [OutputCache(PolicyName = "RecentProjectComments")]
    public async Task<IActionResult> GetComment(int projectId, CancellationToken cancellationToken)
    {
        if (!await ProjectExistsAsync(projectId, cancellationToken))
            return NotFound(new { error = "Project not found." });

        var comments = await context.ProjectComments.AsNoTracking()
            .Where(comment => comment.ProjectId == projectId)
            .OrderBy(comment => comment.CreatedDate).ThenBy(comment => comment.CommentId)
            .Select(comment => new { comment.CommentId, comment.Content, comment.CreatedDate })
            .ToListAsync(cancellationToken);
        return Ok(comments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int projectId, string? content, CancellationToken cancellationToken)
    {
        var text = content?.Trim();
        if (string.IsNullOrWhiteSpace(text) || text.Length > 1000)
            return BadRequest(new { error = "Enter a comment between 1 and 1,000 characters." });
        if (!await ProjectExistsAsync(projectId, cancellationToken))
            return NotFound(new { error = "Project not found." });

        var comment = new ProjectComment { ProjectId = projectId, Content = text, CreatedDate = DateTime.UtcNow };
        await context.ProjectComments.AddAsync(comment, cancellationToken);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
               { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return NotFound(new { error = "Project not found." });
        }

        await outputCache.EvictByTagAsync("project-comments", CancellationToken.None);
        return Ok(new { comment.CommentId, comment.Content, comment.CreatedDate });
    }

    private Task<bool> ProjectExistsAsync(int projectId, CancellationToken cancellationToken) =>
        context.Projects.AnyAsync(project => project.ProjectId == projectId, cancellationToken);
}
