using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class TaskAssignment
{
    [Key] public int Id { get; set; }
    public int TaskId { get; set; }
    public int UserId { get; set; }
    public DateTime AssignedDate { get; set; }
    public WorkTask Task { get; set; }
    public User User { get; set; }
}