using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class WorkTask
{
    [Key]
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime DueDate { get; set; }
    public int ProjectId { get; set; }
    public int UserId { get; set; }
    public Project Project { get; set; }
    public User User { get; set; }
    public ICollection<TaskAssignment> TaskAssignments { get; set; }
}