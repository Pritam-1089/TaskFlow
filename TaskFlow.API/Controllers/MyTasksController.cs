namespace TaskFlow.API.Controllers;

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;

[ApiController]
[Route("api/my-tasks")]
[Authorize]
public class MyTasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public MyTasksController(ITaskService taskService) => _taskService = taskService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetMyTasks()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _taskService.GetMyTasksAsync(userId);
        return Ok(result);
    }
}
