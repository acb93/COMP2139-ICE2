using System.ComponentModel.DataAnnotations;

namespace COMP2139.Areas.ProjectManagement.Models;

public class Project
{
    [Key]
    public int ProjectId { get; set; }

    [Required(ErrorMessage="Project name is required.")]
    [StringLength(100)]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(500)]
    [DataType(DataType.MultilineText)]
    public string Description { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    [DisplayFormat(DataFormatString = "{0:MMMM d, yyyy}", NullDisplayText = "Not set")]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    [DisplayFormat(DataFormatString = "{0:MMMM d, yyyy}", NullDisplayText = "Not set")]
    public DateTime? EndDate { get; set; }
    
    [StringLength(50)]
    public string? Status { get; set; }

    public List<ProjectTask> Tasks { get; set; } = [];
}
