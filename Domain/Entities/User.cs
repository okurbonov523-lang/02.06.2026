using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class User
{
    [Key]
    public int Id { get; set; }
    [Required, MaxLength(100)]
    public string Name { get; set; }
    [Required, MaxLength(100)]
    public string Email { get; set; }
    [Required]
    public DateTime RegistrationDate { get; set; }
    public ICollection<WorkTask> Tasks { get; set; }
    public ICollection<TaskAssignment> TaskAssignments { get; set; }
}