using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TaskManager.API.DTOs;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly TaskService _tasks;
    private readonly IMapper _mapper;

    public TasksController(TaskService tasks, IMapper mapper)
    {
        _tasks = tasks;
        _mapper = mapper;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var task = await _tasks.GetByIdAsync(id);
        if (task == null)
            return NotFound();

        return Ok(_mapper.Map<TaskDto>(task));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tasks = await _tasks.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<TaskDto>>(tasks));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskDto dto)
    {
        var task = _mapper.Map<Task_>(dto);
        await _tasks.AddAsync(task);

        return Ok(_mapper.Map<TaskDto>(task));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateTaskDto dto)
    {
        var task = await _tasks.GetByIdAsync(id);
        if (task == null)
            return NotFound();

        _mapper.Map(dto, task);
        await _tasks.UpdateAsync(task);

        return Ok(_mapper.Map<TaskDto>(task));
    }

    [HttpPost("{taskId}/assign/{userId}")]
    public async Task<IActionResult> Assign(Guid taskId, Guid userId)
    {
        await _tasks.AssignAsync(taskId, userId);
        return Ok();
    }

    [HttpPost("{taskId}/status/{status}")]
    public async Task<IActionResult> ChangeStatus(Guid taskId, TaskStatus_ status)
    {
        var result = await _tasks.ChangeStatusAsync(taskId, status);
        return result ? Ok() : NotFound();
    }

    [HttpPost("{taskId}/priority/{priority}")]
    public async Task<IActionResult> ChangePriority(Guid taskId, TaskPriority priority)
    {
        await _tasks.ChangePriorityAsync(taskId, priority);
        return Ok();
    }

    [HttpPost("{taskId}/comment")]
    public async Task<IActionResult> AddComment(Guid taskId, CreateCommentDto dto)
    {
        await _tasks.AddCommentAsync(taskId, dto.UserId, dto.Message);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _tasks.DeleteAsync(id);
        return NoContent();
    }
}
