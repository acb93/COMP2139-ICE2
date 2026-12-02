using System.ComponentModel.DataAnnotations;

namespace COMP2139.Areas.ProjectManagement.Models;

public class ProjectTask
{
    public int ProjectTaskId { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Task Title")]
    public required string Title { get; set; }

    [Required, StringLength(500)]
    [DataType(DataType.MultilineText)]
    public required string Description { get; set; }

    public int ProjectId { get; set; }

    public Project? Project { get; set; }
}
