namespace TaskFlow.Application.Services;

using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Core.Interfaces;

public class DashboardService : IDashboardService
{
    private readonly IProjectRepository _projectRepo;
    private readonly ITaskRepository _taskRepo;

    public DashboardService(IProjectRepository projectRepo, ITaskRepository taskRepo)
    {
        _projectRepo = projectRepo;
        _taskRepo = taskRepo;
    }

    public async Task<DashboardDto> GetDashboardAsync(int userId)
    {
        var projects = await _projectRepo.GetProjectsByUserIdAsync(userId);
        var tasks = await _taskRepo.GetTasksByUserIdAsync(userId);
        var taskList = tasks.ToList();

        var tasksByStatus = taskList
            .GroupBy(t => t.Status.ToString())
            .ToDictionary(g => g.Key, g => g.Count());

        var tasksByPriority = taskList
            .GroupBy(t => t.Priority.ToString())
            .ToDictionary(g => g.Key, g => g.Count());

        var recentTasks = taskList
            .OrderByDescending(t => t.CreatedAt)
            .Take(5)
            .Select(t => new TaskDto(t.Id, t.Title, t.Description, t.Status, t.Priority, null, t.AssignedToUserId, t.DueDate, t.CreatedAt, 0))
            .ToList();

        return new DashboardDto(
            TotalProjects: projects.Count(),
            TotalTasks: taskList.Count,
            CompletedTasks: taskList.Count(t => t.Status == Core.Enums.TaskStatus.Done),
            OverdueTasks: taskList.Count(t => t.DueDate.HasValue && t.DueDate < DateTime.UtcNow && t.Status != Core.Enums.TaskStatus.Done),
            TasksByStatus: tasksByStatus,
            TasksByPriority: tasksByPriority,
            RecentTasks: recentTasks
        );
    }
}
