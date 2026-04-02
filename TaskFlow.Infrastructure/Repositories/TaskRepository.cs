namespace TaskFlow.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using TaskFlow.Core.Entities;
using TaskFlow.Core.Interfaces;
using TaskFlow.Infrastructure.Data;

public class TaskRepository : Repository<TaskItem>, ITaskRepository
{
    public TaskRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<TaskItem>> GetTasksByProjectIdAsync(int projectId) =>
        await _dbSet
            .Where(t => t.ProjectId == projectId)
            .Include(t => t.AssignedTo)
            .OrderBy(t => t.Status).ThenByDescending(t => t.Priority)
            .ToListAsync();

    public async Task<IEnumerable<TaskItem>> GetTasksByUserIdAsync(int userId) =>
        await _dbSet
            .Where(t => t.AssignedToUserId == userId)
            .Include(t => t.Project)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

    public async Task<TaskItem?> GetTaskWithDetailsAsync(int taskId) =>
        await _dbSet
            .Include(t => t.AssignedTo)
            .Include(t => t.Project)
            .Include(t => t.Comments).ThenInclude(c => c.User)
            .Include(t => t.ActivityLogs).ThenInclude(a => a.User)
            .FirstOrDefaultAsync(t => t.Id == taskId);
}
