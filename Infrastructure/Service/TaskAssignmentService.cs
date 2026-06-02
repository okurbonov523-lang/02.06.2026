using Domain.DTO;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistance.DataContext;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class TaskAssignmentService : ITaskAssignmentService
{
    private readonly AppDbContext _context;

    public TaskAssignmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskAssignmentDto>> GetAllAssignmentsAsync()
    {
        return await _context.TaskAssignments
            .Select(ta => new TaskAssignmentDto
            {
                Id = ta.Id,
                TaskId = ta.TaskId,
                UserId = ta.UserId,
                AssignedDate = ta.AssignedDate
            })
            .ToListAsync();
    }

    public async Task<TaskAssignmentDto?> GetAssignmentByIdAsync(int id)
    {
        var assignment = await _context.TaskAssignments.FindAsync(id);
        if (assignment == null) return null;

        return new TaskAssignmentDto
        {
            Id = assignment.Id,
            TaskId = assignment.TaskId,
            UserId = assignment.UserId,
            AssignedDate = assignment.AssignedDate
        };
    }

    public async Task<bool> CreateAssignmentAsync(CreateTaskAssignmentDto dto)
    {
        var assignment = new TaskAssignment
        {
            TaskId = dto.TaskId,
            UserId = dto.UserId,
            AssignedDate = dto.AssignedDate
        };

        _context.TaskAssignments.Add(assignment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAssignmentAsync(int id, UpdateTaskAssignmentDto dto)
    {
        var assignment = await _context.TaskAssignments.FindAsync(id);
        if (assignment == null) return false;

        assignment.TaskId = dto.TaskId;
        assignment.UserId = dto.UserId;
        assignment.AssignedDate = dto.AssignedDate;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAssignmentAsync(int id)
    {
        var assignment = await _context.TaskAssignments.FindAsync(id);
        if (assignment == null) return false;

        _context.TaskAssignments.Remove(assignment);
        await _context.SaveChangesAsync();
        return true;
    }
}