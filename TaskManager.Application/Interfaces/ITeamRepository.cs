using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface ITeamRepository
{
    Task<Team?> GetByIdAsync(Guid id);
    Task<IEnumerable<Team>> GetAllAsync();
    Task<Team> AddAsync(Team team);
    Task<Team> UpdateAsync(Team team);
    Task<bool> DeleteAsync(Guid id);
}
