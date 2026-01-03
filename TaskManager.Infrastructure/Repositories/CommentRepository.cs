using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly TaskDbContext _context;

    public CommentRepository(TaskDbContext context)
    {
        _context = context;
    }

    public async Task<Comment?> GetByIdAsync(Guid id) =>
        await _context.Comments.FindAsync(id);

    public async Task<IEnumerable<Comment>> GetByTaskIdAsync(Guid taskId) =>
        await _context.Comments
            .Where(c => c.TaskId == taskId)
            .ToListAsync();

    public async Task<Comment> AddAsync(Comment comment)
    {
        await _context.Comments.AddAsync(comment);
        await _context.SaveChangesAsync();
        return comment;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment != null)
        {
            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }
}
