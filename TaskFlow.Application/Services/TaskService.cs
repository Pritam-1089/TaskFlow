namespace TaskFlow.Application.Services;

using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Core.Entities;
using TaskFlow.Core.Interfaces;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepo;
    private readonly IProjectRepository _projectRepo;
    private readonly IUserRepository _userRepo;

    public TaskService(ITaskRepository taskRepo, IProjectRepository projectRepo, IUserRepository userRepo)
    {
        _taskRepo = taskRepo;
        _projectRepo = projectRepo;
        _userRepo = userRepo;
    }

    public async Task<TaskDto> CreateTaskAsync(int projectId, CreateTaskDto dto, int userId)
    {
        var project = await _projectRepo.GetProjectWithMembersAsync(projectId)
            ?? throw new KeyNotFoundException("Project not found.");

        if (!project.Members.Any(m => m.UserId == userId))
            throw new UnauthorizedAccessException("You are not a member of this project.");

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            ProjectId = projectId,
            AssignedToUserId = dto.AssignedToUserId,
            DueDate = dto.DueDate
        };

        await _taskRepo.AddAsync(task);

        var assignee = dto.AssignedToUserId.HasValue ? await _userRepo.GetByIdAsync(dto.AssignedToUserId.Value) : null;
        return new TaskDto(task.Id, task.Title, task.Description, task.Status, task.Priority, assignee?.FullName, task.AssignedToUserId, task.DueDate, task.CreatedAt, 0);
    }

    public async Task<IEnumerable<TaskDto>> GetProjectTasksAsync(int projectId, int userId)
    {
        var project = await _projectRepo.GetProjectWithMembersAsync(projectId)
            ?? throw new KeyNotFoundException("Project not found.");

        if (!project.Members.Any(m => m.UserId == userId))
            throw new UnauthorizedAccessException("You are not a member of this project.");

        var tasks = await _taskRepo.GetTasksByProjectIdAsync(projectId);
        return tasks.Select(t => new TaskDto(t.Id, t.Title, t.Description, t.Status, t.Priority, t.AssignedTo?.FullName, t.AssignedToUserId, t.DueDate, t.CreatedAt, t.Comments.Count));
    }

    public async Task<TaskDetailDto> GetTaskDetailAsync(int taskId, int userId)
    {
        var task = await _taskRepo.GetTaskWithDetailsAsync(taskId)
            ?? throw new KeyNotFoundException("Task not found.");

        return new TaskDetailDto(
            task.Id, task.Title, task.Description, task.Status, task.Priority,
            task.AssignedTo?.FullName, task.AssignedToUserId, task.Project.Name,
            task.DueDate, task.CreatedAt,
            task.Comments.OrderByDescending(c => c.CreatedAt)
                .Select(c => new CommentDto(c.Id, c.Content, c.User.FullName, c.CreatedAt)).ToList(),
            task.ActivityLogs.OrderByDescending(a => a.CreatedAt)
                .Select(a => new ActivityLogDto(a.Id, a.Action, a.User.FullName, a.CreatedAt)).ToList()
        );
    }

    public async Task<TaskDto> UpdateTaskAsync(int taskId, UpdateTaskDto dto, int userId)
    {
        var task = await _taskRepo.GetTaskWithDetailsAsync(taskId)
            ?? throw new KeyNotFoundException("Task not found.");

        if (dto.Title != null) task.Title = dto.Title;
        if (dto.Description != null) task.Description = dto.Description;
        if (dto.Priority.HasValue) task.Priority = dto.Priority.Value;
        if (dto.AssignedToUserId.HasValue) task.AssignedToUserId = dto.AssignedToUserId;
        if (dto.DueDate.HasValue) task.DueDate = dto.DueDate;
        task.UpdatedAt = DateTime.UtcNow;

        await _taskRepo.UpdateAsync(task);
        return new TaskDto(task.Id, task.Title, task.Description, task.Status, task.Priority, task.AssignedTo?.FullName, task.AssignedToUserId, task.DueDate, task.CreatedAt, task.Comments.Count);
    }

    public async Task<TaskDto> UpdateTaskStatusAsync(int taskId, UpdateTaskStatusDto dto, int userId)
    {
        var task = await _taskRepo.GetTaskWithDetailsAsync(taskId)
            ?? throw new KeyNotFoundException("Task not found.");

        var oldStatus = task.Status;
        task.Status = dto.Status;
        task.UpdatedAt = DateTime.UtcNow;

        task.ActivityLogs.Add(new ActivityLog
        {
            Action = $"Status changed from {oldStatus} to {dto.Status}",
            TaskItemId = taskId,
            UserId = userId
        });

        await _taskRepo.UpdateAsync(task);
        return new TaskDto(task.Id, task.Title, task.Description, task.Status, task.Priority, task.AssignedTo?.FullName, task.AssignedToUserId, task.DueDate, task.CreatedAt, task.Comments.Count);
    }

    public async Task DeleteTaskAsync(int taskId, int userId)
    {
        var task = await _taskRepo.GetByIdAsync(taskId)
            ?? throw new KeyNotFoundException("Task not found.");
        await _taskRepo.DeleteAsync(task);
    }

    public async Task<CommentDto> AddCommentAsync(int taskId, CreateCommentDto dto, int userId)
    {
        var task = await _taskRepo.GetTaskWithDetailsAsync(taskId)
            ?? throw new KeyNotFoundException("Task not found.");

        var user = await _userRepo.GetByIdAsync(userId);
        var comment = new Comment
        {
            Content = dto.Content,
            TaskItemId = taskId,
            UserId = userId
        };

        task.Comments.Add(comment);
        task.ActivityLogs.Add(new ActivityLog
        {
            Action = "Added a comment",
            TaskItemId = taskId,
            UserId = userId
        });

        await _taskRepo.UpdateAsync(task);
        return new CommentDto(comment.Id, comment.Content, user!.FullName, comment.CreatedAt);
    }

    public async Task<IEnumerable<TaskDto>> GetMyTasksAsync(int userId)
    {
        var tasks = await _taskRepo.GetTasksByUserIdAsync(userId);
        return tasks.Select(t => new TaskDto(t.Id, t.Title, t.Description, t.Status, t.Priority, null, t.AssignedToUserId, t.DueDate, t.CreatedAt, 0));
    }
}
