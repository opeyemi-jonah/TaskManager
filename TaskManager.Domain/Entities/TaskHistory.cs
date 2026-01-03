using System;

namespace TaskManager.Domain.Entities;

public class TaskHistory
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid TaskId { get; private set; }
    public Task_ Task { get; private set; }

    public string Action { get; private set; }
    public string? OldValue { get; private set; }
    public string? NewValue { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    public TaskHistory(string action, string? oldValue, string? newValue)
    {
        Action = action;
        OldValue = oldValue;
        NewValue = newValue;
    }
}
