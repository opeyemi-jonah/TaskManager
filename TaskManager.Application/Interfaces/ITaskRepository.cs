using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface ITaskRepository
{
    Task<Task_?> GetByIdAsync(Guid id);
    Task<IEnumerable<Task_>> GetAllAsync();
    Task<Task_> AddAsync(Task_ task);
    Task<Task_> UpdateAsync(Task_ task);
    Task<bool> DeleteAsync(Guid id);
}
