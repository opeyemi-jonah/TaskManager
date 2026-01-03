using System;

namespace TaskManager.Domain.Entities;

public class Comment
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid UserId { get; private set; }
    public User User { get; private set; }

    public Guid TaskId { get; private set; }
    public Task_ Task { get; private set; }

    public string Message { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    public Comment(Guid userId, Guid taskId, string message)
    {
        UserId = userId;
        TaskId = taskId;
        Message = message;
    }
}
