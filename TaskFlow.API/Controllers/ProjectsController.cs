namespace TaskFlow.API.Controllers;

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService) => _projectService = projectService;

    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<ActionResult<ProjectDto>> Create(CreateProjectDto dto)
    {
        var result = await _projectService.CreateProjectAsync(dto, UserId);
        return CreatedAtAction(nameof(GetDetail), new { id = result.Id }, result);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectDto>>> GetAll()
    {
        var result = await _projectService.GetUserProjectsAsync(UserId);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectDetailDto>> GetDetail(int id)
    {
        var result = await _projectService.GetProjectDetailAsync(id, UserId);
        return Ok(result);
    }

    [HttpPost("{id}/members")]
    public async Task<ActionResult<MemberDto>> AddMember(int id, AddMemberDto dto)
    {
        var result = await _projectService.AddMemberAsync(id, dto, UserId);
        return Ok(result);
    }

    [HttpDelete("{id}/members/{memberId}")]
    public async Task<IActionResult> RemoveMember(int id, int memberId)
    {
        await _projectService.RemoveMemberAsync(id, memberId, UserId);
        return NoContent();
    }
}
