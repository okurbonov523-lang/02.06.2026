namespace Domain.DTO;

public class UpdateTaskAssignmentDto
{
    public int TaskId { get; set; }
    public int UserId { get; set; }
    public DateTime AssignedDate { get; set; }
}