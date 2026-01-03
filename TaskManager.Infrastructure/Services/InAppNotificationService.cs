using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Services
{
    public class InAppNotificationService : INotificationRepository
    {
        public Task<Notification> AddAsync(Notification notification)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Notification>> GetByUserIdAsync(Guid userId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> MarkAsReadAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
