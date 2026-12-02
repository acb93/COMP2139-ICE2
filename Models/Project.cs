using System.ComponentModel.DataAnnotations;

namespace COMP2139.Models;

public class Project
{
    [Key]
    public int ProjectId { get; set; }

    [Required(ErrorMessage="Project name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }
    
    [StringLength(50)]
    public string? Status { get; set; }

    public List<ProjectTask> Tasks { get; set; } = [];
}
