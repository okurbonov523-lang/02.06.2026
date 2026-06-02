using Domain.DTO;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/assignments")]
public class TaskAssignmentController : ControllerBase
{
    private readonly ITaskAssignmentService _assignmentService;

    public TaskAssignmentController(ITaskAssignmentService assignmentService)
    {
        _assignmentService = assignmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var assignments = await _assignmentService.GetAllAssignmentsAsync();
        return Ok(assignments);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var assignment = await _assignmentService.GetAssignmentByIdAsync(id);
        if (assignment == null)
            return NotFound($"Assignment with Id {id} not found");
        return Ok(assignment);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskAssignmentDto dto)
    {
        var result = await _assignmentService.CreateAssignmentAsync(dto);
        if (!result)
            return BadRequest("Failed to create assignment");
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateTaskAssignmentDto dto)
    {
        var result = await _assignmentService.UpdateAssignmentAsync(id, dto);
        if (!result)
            return NotFound($"Assignment with Id {id} not found");
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _assignmentService.DeleteAssignmentAsync(id);
        if (!result)
            return NotFound($"Assignment with Id {id} not found");
        return Ok(result);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(int userId)
    {
        var assignments = await _assignmentService.GetAssignmentsByUserAsync(userId);
        return Ok(assignments);
    }

    [HttpGet("task/{taskId}")]
    public async Task<IActionResult> GetByTask(int taskId)
    {
        var assignments = await _assignmentService.GetAssignmentsByTaskAsync(taskId);
        return Ok(assignments);
    }
}