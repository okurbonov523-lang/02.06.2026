using Domain.DTO;

namespace Domain.Interfaces;

public interface ITaskAssignmentService
{
    Task<List<TaskAssignmentDto>> GetAllAssignmentsAsync();
    Task<TaskAssignmentDto?> GetAssignmentByIdAsync(int id);
    Task<bool> CreateAssignmentAsync(CreateTaskAssignmentDto dto);
    Task<bool> UpdateAssignmentAsync(int id, UpdateTaskAssignmentDto dto);
    Task<bool> DeleteAssignmentAsync(int id);
}