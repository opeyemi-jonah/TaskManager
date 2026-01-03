using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services;

public class NotificationService
{
    private readonly INotificationRepository _notifications;

    public NotificationService(INotificationRepository notifications)
    {
        _notifications = notifications;
    }

    public Task<IEnumerable<Notification>> GetByUserIdAsync(Guid userId) =>
        _notifications.GetByUserIdAsync(userId);

    public Task<Notification> AddAsync(Notification notification) =>
        _notifications.AddAsync(notification);

    public Task<bool> MarkAsReadAsync(Guid id) =>
        _notifications.MarkAsReadAsync(id);
}
