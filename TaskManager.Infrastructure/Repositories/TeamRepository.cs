using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories;

public class TeamRepository : ITeamRepository
{
    private readonly TaskDbContext _context;

    public TeamRepository(TaskDbContext context)
    {
        _context = context;
    }

    public async Task<Team?> GetByIdAsync(Guid id) =>
        await _context.Teams
            .Include(t => t.Members)
            .Include(t => t.Projects)
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<IEnumerable<Team>> GetAllAsync() =>
        await _context.Teams.ToListAsync();

    public async Task<Team> AddAsync(Team team)
    {
        await _context.Teams.AddAsync(team);
        await _context.SaveChangesAsync();
        return team;

    }

    public async Task<Team> UpdateAsync(Team team)
    {
        _context.Teams.Update(team);
        await _context.SaveChangesAsync();
        return team;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var team = await _context.Teams.FindAsync(id);
        if (team != null)
        {
            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }
}
