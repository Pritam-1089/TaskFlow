namespace TaskFlow.Application.Interfaces;

using TaskFlow.Application.DTOs;

public interface IProjectService
{
    Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto, int userId);
    Task<IEnumerable<ProjectDto>> GetUserProjectsAsync(int userId);
    Task<ProjectDetailDto> GetProjectDetailAsync(int projectId, int userId);
    Task<MemberDto> AddMemberAsync(int projectId, AddMemberDto dto, int userId);
    Task RemoveMemberAsync(int projectId, int memberId, int userId);
}
