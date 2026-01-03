using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly TaskDbContext _context;

    public TaskRepository(TaskDbContext context)
    {
        _context = context;
    }

    public async Task<Task_?> GetByIdAsync(Guid id) => await _context.Tasks
            .Include(t => t.Comments)
            .Include(t => t.History)
            .Include(t => t.Assignee)
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<IEnumerable<Task_>> GetAllAsync() => await _context.Tasks.ToListAsync();
    
        

    public async Task<Task_> AddAsync(Task_ task)
    {
        await _context.Tasks.AddAsync(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<Task_> UpdateAsync(Task_ task)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task != null)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }
}
