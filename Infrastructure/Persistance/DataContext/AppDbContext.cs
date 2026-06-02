using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistance.DataContext;

public class AppDbContext(DbContextOptions<AppDbContext>  options): DbContext(options)
{
    public DbSet<Project> Projects { get; set; }
    public DbSet<TaskAssignment> TaskAssignments { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<WorkTask> WorkTasks { get; set; }
}