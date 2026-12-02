using System.ComponentModel.DataAnnotations;

namespace COMP2139.Models;

public class ProjectTask
{
    public int ProjectTaskId { get; set; }

    [Required, StringLength(100)]
    public required string Title { get; set; }

    [Required, StringLength(500)]
    public required string Description { get; set; }

    public int ProjectId { get; set; }

    public Project? Project { get; set; }
}
