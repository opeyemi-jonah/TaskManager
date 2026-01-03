using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TaskManager.API.DTOs;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamsController : ControllerBase
{
    private readonly TeamService _teams;
    private readonly IMapper _mapper;

    public TeamsController(TeamService teams, IMapper mapper)
    {
        _teams = teams;
        _mapper = mapper;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var team = await _teams.GetByIdAsync(id);
        if (team == null)
            return NotFound();

        return Ok(_mapper.Map<TeamDto>(team));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var teams = await _teams.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<TeamDto>>(teams));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTeamDto dto)
    {
        var team = _mapper.Map<Team>(dto);
        await _teams.AddAsync(team);

        return Ok(_mapper.Map<TeamDto>(team));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateTeamDto dto)
    {
        var team = await _teams.GetByIdAsync(id);
        if (team == null)
            return NotFound();

        _mapper.Map(dto, team);
        await _teams.UpdateAsync(team);

        return Ok(_mapper.Map<TeamDto>(team));
    }

    [HttpPost("{teamId}/members/{userId}")]
    public async Task<IActionResult> AddMember(Guid teamId, Guid userId)
    {
        await _teams.AddMemberAsync(teamId, userId);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _teams.DeleteAsync(id);
        return NoContent();
    }
}
