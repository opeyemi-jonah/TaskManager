using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TaskManager.API.DTOs;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly ProjectService _projects;
    private readonly IMapper _mapper;

    public ProjectsController(ProjectService projects, IMapper mapper)
    {
        _projects = projects;
        _mapper = mapper;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var project = await _projects.GetByIdAsync(id);
        if (project == null)
            return NotFound();

        return Ok(_mapper.Map<ProjectDto>(project));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var projects = await _projects.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<ProjectDto>>(projects));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProjectDto dto)
    {
        var project = _mapper.Map<Project>(dto);
        await _projects.AddAsync(project);

        return Ok(_mapper.Map<ProjectDto>(project));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateProjectDto dto)
    {
        var project = await _projects.GetByIdAsync(id);
        if (project == null)
            return NotFound();

        _mapper.Map(dto, project);
        await _projects.UpdateAsync(project);

        return Ok(_mapper.Map<ProjectDto>(project));
    }

    [HttpPost("{projectId}/owner/{userId}")]
    public async Task<IActionResult> AssignOwner(Guid projectId, Guid userId)
    {
        await _projects.AssignOwnerAsync(projectId, userId);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _projects.DeleteAsync(id);
        return NoContent();
    }
}
