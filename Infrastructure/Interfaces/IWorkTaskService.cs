using Domain.DTO;

namespace Domain.Interfaces;

public interface IWorkTaskService
{
    Task<List<WorkTaskDto>> GetAllTasksAsync();
    Task<WorkTaskDto?> GetTaskByIdAsync(int id);
    Task<bool> CreateTaskAsync(CreateWorkTaskDto dto);
    Task<bool> UpdateTaskAsync(int id, UpdateWorkTaskDto dto);
    Task<bool> DeleteTaskAsync(int id);
}