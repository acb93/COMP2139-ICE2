using COMP2139.Areas.ProjectManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace COMP2139.Data;

internal static class DemoData
{
    private const string ProjectName = "Campus Open House";

    public static async Task EnsureSeededAsync(ApplicationDbContext context)
    {
        if (await context.Projects.AnyAsync(project => project.Name == ProjectName))
            return;

        var today = DateTime.UtcNow.Date;
        context.Projects.Add(new Project
        {
            Name = ProjectName,
            Description = "Coordinate the equipment and room for the campus open house.",
            StartDate = today,
            EndDate = today.AddDays(7),
            Status = "In Progress",
            Tasks =
            [
                new ProjectTask
                {
                    Title = "Confirm room and equipment",
                    Description = "Check the room booking and prepare a list of the equipment needed."
                }
            ]
        });
        await context.SaveChangesAsync();
    }
}
