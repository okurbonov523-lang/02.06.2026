using Domain.DTO;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/tasks")]
public class WorkTaskController : ControllerBase
{
    private readonly IWorkTaskService _taskService;

    public WorkTaskController(IWorkTaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tasks = await _taskService.GetAllTasksAsync();
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        if (task == null)
            return NotFound($"Task with Id {id} not found");
        return Ok(task);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateWorkTaskDto dto)
    {
        var result = await _taskService.CreateTaskAsync(dto);
        if (!result)
            return BadRequest("Failed to create task");
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateWorkTaskDto dto)
    {
        var result = await _taskService.UpdateTaskAsync(id, dto);
        if (!result)
            return NotFound($"Task with Id {id} not found");
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _taskService.DeleteTaskAsync(id);
        if (!result)
            return NotFound($"Task with Id {id} not found");
        return Ok(result);
    }

    [HttpGet("project/{projectId}")]
    public async Task<IActionResult> GetByProject(int projectId)
    {
        var tasks = await _taskService.GetTasksByProjectAsync(projectId);
        return Ok(tasks);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(int userId)
    {
        var tasks = await _taskService.GetTasksByUserAsync(userId);
        return Ok(tasks);
    }

    [HttpGet("due-soon/{days}")]
    public async Task<IActionResult> GetDueSoon(int days)
    {
        var tasks = await _taskService.GetTasksDueSoonAsync(days);
        return Ok(tasks);
    }
}