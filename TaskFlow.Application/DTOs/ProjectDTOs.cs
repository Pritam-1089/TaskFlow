namespace TaskFlow.Application.DTOs;

using TaskFlow.Core.Enums;

public record CreateProjectDto(string Name, string? Description);
public record ProjectDto(int Id, string Name, string? Description, string CreatedBy, DateTime CreatedAt, int MemberCount, int TaskCount);
public record ProjectDetailDto(int Id, string Name, string? Description, string CreatedBy, DateTime CreatedAt, List<MemberDto> Members, List<TaskDto> Tasks);
public record AddMemberDto(int UserId, ProjectRole Role);
public record MemberDto(int Id, int UserId, string FullName, string Email, ProjectRole Role, DateTime JoinedAt);
