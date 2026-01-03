namespace TaskManager.Domain.Entities;

public class Notification
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid UserId { get; private set; }
    public User User { get; private set; }

    public Guid TaskId { get; private set; }
    public Task_ Task { get; private set; }

    public string Message { get; private set; }
    public bool IsRead { get; private set; } = false;

    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    public Notification(Guid userId, Guid taskId, string message)
    {
        UserId = userId;
        TaskId = taskId;
        Message = message;
    }

    public void MarkAsRead()
    {
        IsRead = true;
    }
}
