namespace TaskFlow.Application.DTOs;

using TaskFlow.Core.Enums;

public record CreateTaskDto(string Title, string? Description, TaskPriority Priority, int? AssignedToUserId, DateTime? DueDate);
public record UpdateTaskDto(string? Title, string? Description, TaskPriority? Priority, int? AssignedToUserId, DateTime? DueDate);
public record UpdateTaskStatusDto(TaskStatus Status);
public record TaskDto(int Id, string Title, string? Description, TaskStatus Status, TaskPriority Priority, string? AssignedTo, int? AssignedToUserId, DateTime? DueDate, DateTime CreatedAt, int CommentCount);
public record TaskDetailDto(int Id, string Title, string? Description, TaskStatus Status, TaskPriority Priority, string? AssignedTo, int? AssignedToUserId, string ProjectName, DateTime? DueDate, DateTime CreatedAt, List<CommentDto> Comments, List<ActivityLogDto> ActivityLogs);
public record CommentDto(int Id, string Content, string UserName, DateTime CreatedAt);
public record CreateCommentDto(string Content);
public record ActivityLogDto(int Id, string Action, string UserName, DateTime CreatedAt);
