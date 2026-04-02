namespace TaskFlow.API.Controllers;

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TaskFlow.API.Hubs;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;

[ApiController]
[Route("api/projects/{projectId}/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly IHubContext<TaskHub> _hubContext;

    public TasksController(ITaskService taskService, IHubContext<TaskHub> hubContext)
    {
        _taskService = taskService;
        _hubContext = hubContext;
    }

    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create(int projectId, CreateTaskDto dto)
    {
        var result = await _taskService.CreateTaskAsync(projectId, dto, UserId);
        await _hubContext.Clients.Group($"project-{projectId}").SendAsync("TaskCreated", result);
        return CreatedAtAction(nameof(GetDetail), new { projectId, taskId = result.Id }, result);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetAll(int projectId)
    {
        var result = await _taskService.GetProjectTasksAsync(projectId, UserId);
        return Ok(result);
    }

    [HttpGet("{taskId}")]
    public async Task<ActionResult<TaskDetailDto>> GetDetail(int projectId, int taskId)
    {
        var result = await _taskService.GetTaskDetailAsync(taskId, UserId);
        return Ok(result);
    }

    [HttpPut("{taskId}")]
    public async Task<ActionResult<TaskDto>> Update(int projectId, int taskId, UpdateTaskDto dto)
    {
        var result = await _taskService.UpdateTaskAsync(taskId, dto, UserId);
        await _hubContext.Clients.Group($"project-{projectId}").SendAsync("TaskUpdated", result);
        return Ok(result);
    }

    [HttpPatch("{taskId}/status")]
    public async Task<ActionResult<TaskDto>> UpdateStatus(int projectId, int taskId, UpdateTaskStatusDto dto)
    {
        var result = await _taskService.UpdateTaskStatusAsync(taskId, dto, UserId);
        await _hubContext.Clients.Group($"project-{projectId}").SendAsync("TaskStatusChanged", result);
        return Ok(result);
    }

    [HttpDelete("{taskId}")]
    public async Task<IActionResult> Delete(int projectId, int taskId)
    {
        await _taskService.DeleteTaskAsync(taskId, UserId);
        await _hubContext.Clients.Group($"project-{projectId}").SendAsync("TaskDeleted", taskId);
        return NoContent();
    }

    [HttpPost("{taskId}/comments")]
    public async Task<ActionResult<CommentDto>> AddComment(int projectId, int taskId, CreateCommentDto dto)
    {
        var result = await _taskService.AddCommentAsync(taskId, dto, UserId);
        await _hubContext.Clients.Group($"project-{projectId}").SendAsync("CommentAdded", new { taskId, comment = result });
        return Ok(result);
    }
}
