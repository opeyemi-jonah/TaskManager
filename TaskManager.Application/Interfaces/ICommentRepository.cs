using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface ICommentRepository
{
    Task<Comment?> GetByIdAsync(Guid id);
    Task<IEnumerable<Comment>> GetByTaskIdAsync(Guid taskId);
    Task<Comment> AddAsync(Comment comment);
    Task<bool> DeleteAsync(Guid id);
}
