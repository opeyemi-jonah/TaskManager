using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services;

public class TeamService
{
    private readonly ITeamRepository _teams;
    private readonly IUserRepository _users;

    public TeamService(ITeamRepository teams, IUserRepository users)
    {
        _teams = teams;
        _users = users;
    }

    public Task<Team?> GetByIdAsync(Guid id) =>
        _teams.GetByIdAsync(id);

    public Task<IEnumerable<Team>> GetAllAsync() =>
        _teams.GetAllAsync();

    public Task AddAsync(Team team) =>
        _teams.AddAsync(team);

    public Task UpdateAsync(Team team) =>
        _teams.UpdateAsync(team);

    public Task DeleteAsync(Guid id) =>
        _teams.DeleteAsync(id);

    public async Task AddMemberAsync(Guid teamId, Guid userId)
    {
        var team = await _teams.GetByIdAsync(teamId);
        var user = await _users.GetByIdAsync(userId);

        if (team == null || user == null)
            return;

        team.AddMember(user);
        await _teams.UpdateAsync(team);
    }
}
