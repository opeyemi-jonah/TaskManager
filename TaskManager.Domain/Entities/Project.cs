using System;

namespace TaskManager.Domain.Entities;

public class Project
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Name { get; private set; }
    public string? Description { get; private set; }

    public Guid TeamId { get; private set; }
    public Team Team { get; private set; }

    public Guid? OwnerId { get; private set; }
    public User? Owner { get; private set; }

    public List<Task_> Tasks { get; private set; } = [];

    public DateTimeOffset? Deadline { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    public Project(string name, Guid teamId, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Project name cannot be empty.", nameof(name));

        Name = name;
        TeamId = teamId;
        Description = description;
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Project name cannot be empty.", nameof(newName));

        Name = newName;
    }

    public void ChangeDescription(string? newDescription)
    {
        Description = newDescription;
    }

    public void AssignOwner(User user)
    {
        Owner = user ?? throw new ArgumentNullException(nameof(user));
        OwnerId = user.Id;
    }

    public void AddTask(Task_ task)
    {
        if (task == null)
            throw new ArgumentNullException(nameof(task));

        Tasks.Add(task);
    }

    public void SetDeadline(DateTimeOffset deadline)
    {
        Deadline = deadline;
    }
}
