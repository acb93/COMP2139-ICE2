using COMP2139.Areas.ProjectManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace COMP2139.ViewComponents;

public class ProjectSummaryViewComponent : ViewComponent
{
    public Task<IViewComponentResult> InvokeAsync(Project project) =>
        Task.FromResult<IViewComponentResult>(View(project));
}
