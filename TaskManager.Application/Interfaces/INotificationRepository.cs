using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface INotificationRepository
{
    Task<IEnumerable<Notification>> GetByUserIdAsync(Guid userId);
    Task<Notification> AddAsync(Notification notification);
    Task<bool> MarkAsReadAsync(Guid id);
}
