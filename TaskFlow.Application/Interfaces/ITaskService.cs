namespace TaskFlow.Application.Interfaces;

using TaskFlow.Application.DTOs;

public interface ITaskService
{
    Task<TaskDto> CreateTaskAsync(int projectId, CreateTaskDto dto, int userId);
    Task<IEnumerable<TaskDto>> GetProjectTasksAsync(int projectId, int userId);
    Task<TaskDetailDto> GetTaskDetailAsync(int taskId, int userId);
    Task<TaskDto> UpdateTaskAsync(int taskId, UpdateTaskDto dto, int userId);
    Task<TaskDto> UpdateTaskStatusAsync(int taskId, UpdateTaskStatusDto dto, int userId);
    Task DeleteTaskAsync(int taskId, int userId);
    Task<CommentDto> AddCommentAsync(int taskId, CreateCommentDto dto, int userId);
    Task<IEnumerable<TaskDto>> GetMyTasksAsync(int userId);
}
