using Domain.DTO;

namespace Domain.Interfaces;

public interface IProjectService
{
    Task<List<ProjectDto>> GetAllProjectsAsync();
    Task<ProjectDto?> GetProjectByIdAsync(int id);
    Task<bool> CreateProjectAsync(CreateProjectDto dto);
    Task<bool> UpdateProjectAsync(int id, UpdateProjectDto dto);
    Task<bool> DeleteProjectAsync(int id);
}