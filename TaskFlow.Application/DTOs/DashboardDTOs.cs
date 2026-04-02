namespace TaskFlow.Application.DTOs;

public record DashboardDto(
    int TotalProjects,
    int TotalTasks,
    int CompletedTasks,
    int OverdueTasks,
    Dictionary<string, int> TasksByStatus,
    Dictionary<string, int> TasksByPriority,
    List<TaskDto> RecentTasks
);
