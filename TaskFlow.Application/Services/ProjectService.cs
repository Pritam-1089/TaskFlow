namespace TaskFlow.Application.Services;

using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Core.Entities;
using TaskFlow.Core.Enums;
using TaskFlow.Core.Interfaces;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepo;
    private readonly IUserRepository _userRepo;

    public ProjectService(IProjectRepository projectRepo, IUserRepository userRepo)
    {
        _projectRepo = projectRepo;
        _userRepo = userRepo;
    }

    public async Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto, int userId)
    {
        var project = new Project
        {
            Name = dto.Name,
            Description = dto.Description,
            CreatedByUserId = userId
        };

        await _projectRepo.AddAsync(project);

        // Add creator as Admin member
        var member = new ProjectMember { ProjectId = project.Id, UserId = userId, Role = ProjectRole.Admin };
        var fullProject = await _projectRepo.GetProjectWithMembersAsync(project.Id);
        fullProject!.Members.Add(member);
        await _projectRepo.UpdateAsync(fullProject);

        var user = await _userRepo.GetByIdAsync(userId);
        return new ProjectDto(project.Id, project.Name, project.Description, user!.FullName, project.CreatedAt, 1, 0);
    }

    public async Task<IEnumerable<ProjectDto>> GetUserProjectsAsync(int userId)
    {
        var projects = await _projectRepo.GetProjectsByUserIdAsync(userId);
        return projects.Select(p => new ProjectDto(
            p.Id, p.Name, p.Description, p.CreatedBy.FullName, p.CreatedAt,
            p.Members.Count, p.Tasks.Count
        ));
    }

    public async Task<ProjectDetailDto> GetProjectDetailAsync(int projectId, int userId)
    {
        var project = await _projectRepo.GetProjectWithTasksAsync(projectId)
            ?? throw new KeyNotFoundException("Project not found.");

        if (!project.Members.Any(m => m.UserId == userId))
            throw new UnauthorizedAccessException("You are not a member of this project.");

        return new ProjectDetailDto(
            project.Id, project.Name, project.Description,
            project.CreatedBy?.FullName ?? "Unknown", project.CreatedAt,
            project.Members.Select(m => new MemberDto(m.Id, m.UserId, m.User.FullName, m.User.Email, m.Role, m.JoinedAt)).ToList(),
            project.Tasks.Select(t => new TaskDto(t.Id, t.Title, t.Description, t.Status, t.Priority, t.AssignedTo?.FullName, t.AssignedToUserId, t.DueDate, t.CreatedAt, t.Comments.Count)).ToList()
        );
    }

    public async Task<MemberDto> AddMemberAsync(int projectId, AddMemberDto dto, int userId)
    {
        var project = await _projectRepo.GetProjectWithMembersAsync(projectId)
            ?? throw new KeyNotFoundException("Project not found.");

        var requester = project.Members.FirstOrDefault(m => m.UserId == userId);
        if (requester == null || requester.Role != ProjectRole.Admin)
            throw new UnauthorizedAccessException("Only project admins can add members.");

        if (project.Members.Any(m => m.UserId == dto.UserId))
            throw new InvalidOperationException("User is already a member.");

        var user = await _userRepo.GetByIdAsync(dto.UserId)
            ?? throw new KeyNotFoundException("User not found.");

        var member = new ProjectMember { ProjectId = projectId, UserId = dto.UserId, Role = dto.Role };
        project.Members.Add(member);
        await _projectRepo.UpdateAsync(project);

        return new MemberDto(member.Id, user.Id, user.FullName, user.Email, member.Role, member.JoinedAt);
    }

    public async Task RemoveMemberAsync(int projectId, int memberId, int userId)
    {
        var project = await _projectRepo.GetProjectWithMembersAsync(projectId)
            ?? throw new KeyNotFoundException("Project not found.");

        var requester = project.Members.FirstOrDefault(m => m.UserId == userId);
        if (requester == null || requester.Role != ProjectRole.Admin)
            throw new UnauthorizedAccessException("Only project admins can remove members.");

        var member = project.Members.FirstOrDefault(m => m.Id == memberId)
            ?? throw new KeyNotFoundException("Member not found.");

        project.Members.Remove(member);
        await _projectRepo.UpdateAsync(project);
    }
}
