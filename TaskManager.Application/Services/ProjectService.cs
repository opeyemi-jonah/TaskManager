using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services;

public class ProjectService
{
    private readonly IProjectRepository _projects;
    private readonly ITeamRepository _teams;
    private readonly IUserRepository _users;

    public ProjectService(
        IProjectRepository projects,
        ITeamRepository teams,
        IUserRepository users)
    {
        _projects = projects;
        _teams = teams;
        _users = users;
    }

    public Task<Project?> GetByIdAsync(Guid id) =>
        _projects.GetByIdAsync(id);

    public Task<IEnumerable<Project>> GetAllAsync() =>
        _projects.GetAllAsync();

    public Task<Project> AddAsync(Project project) =>
        _projects.AddAsync(project);

    public Task<Project> UpdateAsync(Project project) =>
        _projects.UpdateAsync(project);

    public Task<bool> DeleteAsync(Guid id) =>
        _projects.DeleteAsync(id);

    public async Task<Guid?> AssignOwnerAsync(Guid projectId, Guid userId)
    {
        var project = await _projects.GetByIdAsync(projectId);
        var user = await _users.GetByIdAsync(userId);

        if (project == null || user == null)
            return null;

        project.AssignOwner(user);
        await _projects.UpdateAsync(project);
        return userId;
    }
}
