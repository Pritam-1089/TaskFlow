namespace TaskFlow.Core.Interfaces;

using TaskFlow.Core.Entities;
using TaskFlow.Core.Enums;

public interface ITaskRepository : IRepository<TaskItem>
{
    Task<IEnumerable<TaskItem>> GetTasksByProjectIdAsync(int projectId);
    Task<IEnumerable<TaskItem>> GetTasksByUserIdAsync(int userId);
    Task<TaskItem?> GetTaskWithDetailsAsync(int taskId);
}
