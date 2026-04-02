namespace TaskFlow.Core.Interfaces;

using TaskFlow.Core.Entities;

public interface IProjectRepository : IRepository<Project>
{
    Task<IEnumerable<Project>> GetProjectsByUserIdAsync(int userId);
    Task<Project?> GetProjectWithMembersAsync(int projectId);
    Task<Project?> GetProjectWithTasksAsync(int projectId);
}
