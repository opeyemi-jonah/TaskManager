using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly TaskDbContext _context;

    public NotificationRepository(TaskDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Notification>> GetByUserIdAsync(Guid userId) =>
        await _context.Notifications
            .Where(n => n.UserId == userId)
            .ToListAsync();

    public async Task<Notification> AddAsync(Notification notification)
    {
        await _context.Notifications.AddAsync(notification);
        await _context.SaveChangesAsync();
        return notification;
    }

    public async Task<bool> MarkAsReadAsync(Guid id)
    {
        var notification = await _context.Notifications.FindAsync(id);
        if (notification != null)
        {
            notification.MarkAsRead();
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }
}
