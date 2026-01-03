using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface ITaskHistoryRepository
{
    Task<IEnumerable<TaskHistory>> GetByTaskIdAsync(Guid taskId);
    Task<TaskHistory> AddAsync(TaskHistory history);
}
