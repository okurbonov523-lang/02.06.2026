using Domain.DTO;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistance.DataContext;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class WorkTaskService : IWorkTaskService
{
    private readonly AppDbContext _context;

    public WorkTaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<WorkTaskDto>> GetAllTasksAsync()
    {
        return await _context.WorkTasks
            .Select(t => new WorkTaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                DueDate = t.DueDate,
                ProjectId = t.ProjectId,
                UserId = t.UserId
            })
            .ToListAsync();
    }

    public async Task<WorkTaskDto?> GetTaskByIdAsync(int id)
    {
        var task = await _context.WorkTasks.FindAsync(id);
        if (task == null) return null;

        return new WorkTaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            ProjectId = task.ProjectId,
            UserId = task.UserId
        };
    }

    public async Task<bool> CreateTaskAsync(CreateWorkTaskDto dto)
    {
        var task = new WorkTask
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            ProjectId = dto.ProjectId,
            UserId = dto.UserId
        };

        _context.WorkTasks.Add(task);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateTaskAsync(int id, UpdateWorkTaskDto dto)
    {
        var task = await _context.WorkTasks.FindAsync(id);
        if (task == null) return false;

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.DueDate = dto.DueDate;
        task.ProjectId = dto.ProjectId;
        task.UserId = dto.UserId;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await _context.WorkTasks.FindAsync(id);
        if (task == null) return false;

        _context.WorkTasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<WorkTaskDto>> GetTasksByProjectAsync(int projectId)
    {
        return await _context.WorkTasks
            .Where(t => t.ProjectId == projectId)
            .Select(t => new WorkTaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                DueDate = t.DueDate,
                ProjectId = t.ProjectId,
                UserId = t.UserId
            })
            .ToListAsync();
    }

    public async Task<List<WorkTaskDto>> GetTasksByUserAsync(int userId)
    {
        return await _context.WorkTasks
            .Where(t => t.UserId == userId)
            .Select(t => new WorkTaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                DueDate = t.DueDate,
                ProjectId = t.ProjectId,
                UserId = t.UserId
            })
            .ToListAsync();
    }

    public async Task<List<WorkTaskDto>> GetTasksDueSoonAsync(int days)
    {
        var soon = DateTime.UtcNow.AddDays(days);
        return await _context.WorkTasks
            .Where(t => t.DueDate <= soon)
            .Select(t => new WorkTaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                DueDate = t.DueDate,
                ProjectId = t.ProjectId,
                UserId = t.UserId
            })
            .ToListAsync();
    }
}