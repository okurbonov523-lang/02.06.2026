using Domain.DTO;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var projects = await _projectService.GetAllProjectsAsync();
        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var project = await _projectService.GetProjectByIdAsync(id);
        if (project == null)
            return NotFound($"Project with Id {id} not found");
        return Ok(project);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProjectDto dto)
    {
        var result = await _projectService.CreateProjectAsync(dto);
        if (!result)
            return BadRequest("Failed to create project");
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateProjectDto dto)
    {
        var result = await _projectService.UpdateProjectAsync(id, dto);
        if (!result)
            return NotFound($"Project with Id {id} not found");
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _projectService.DeleteProjectAsync(id);
        if (!result)
            return NotFound($"Project with Id {id} not found");
        return Ok(result);
    }

    [HttpGet("most-tasks")]
    public async Task<IActionResult> GetProjectsWithMostTasks()
    {
        var projects = await _projectService.GetProjectsWithMostTasksAsync();
        return Ok(projects);
    }
}