using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories;

public class TaskHistoryRepository : ITaskHistoryRepository
{
    private readonly TaskDbContext _context;

    public TaskHistoryRepository(TaskDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskHistory>> GetByTaskIdAsync(Guid taskId) =>
        await _context.TaskHistories
            .Where(h => h.TaskId == taskId)
            .ToListAsync();

    public async Task<TaskHistory> AddAsync(TaskHistory history)
    {
        await _context.TaskHistories.AddAsync(history);
        await _context.SaveChangesAsync();
        return history;
    }
}
