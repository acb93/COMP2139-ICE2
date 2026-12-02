using System.ComponentModel.DataAnnotations;

namespace COMP2139.Areas.ProjectManagement.Models;

public class ProjectComment
{
    [Key]
    public int CommentId { get; set; }

    [Required, StringLength(1000)]
    public required string Content { get; set; }

    public int ProjectId { get; set; }
    public Project? Project { get; set; }
    public DateTime CreatedDate { get; set; }
}
