using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Project
{
    [Key]
    public int Id { get; set; }
    [Required, MaxLength(50)]
    public string Name { get; set; }
    [Required, MaxLength(500)]
    public string Description { get; set; }
    [Required]
    public DateTime StartDate { get; set; }
    [Required]
    public DateTime EndDate { get; set; }
    public ICollection<WorkTask> Tasks { get; set; }
}