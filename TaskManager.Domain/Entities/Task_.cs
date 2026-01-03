using TaskManager.Domain.Enums;
namespace TaskManager.Domain.Entities;

public class Task_
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Title { get; private set; }
    public string? Description { get; private set; }

    public TaskStatus_ Status { get; private set; } = TaskStatus_.ToDo;
    public TaskPriority Priority { get; private set; } = TaskPriority.Medium;

    public Guid ProjectId { get; private set; }
    public Project Project { get; private set; }

    public Guid? AssigneeId { get; private set; }
    public User? Assignee { get; private set; }

    public List<Comment> Comments { get; private set; } = new();
    public List<TaskHistory> History { get; private set; } = new();

    public DateTimeOffset? DueDate { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    public Task_(string title, Guid projectId, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title cannot be empty.", nameof(title));

        Title = title;
        ProjectId = projectId;
        Description = description;
    }

    public void AssignTo(User user)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        Assignee = user;
        AssigneeId = user.Id;

        AddHistory($"Assigned to {user.Name}");
    }

    public void ChangeStatus(TaskStatus_ newStatus)
    {
        Status = newStatus;
        AddHistory($"Status changed to {newStatus}");
    }

    public void ChangePriority(TaskPriority newPriority)
    {
        Priority = newPriority;
        AddHistory($"Priority changed to {newPriority}");
    }

    public void SetDueDate(DateTimeOffset dueDate)
    {
        DueDate = dueDate;
        AddHistory($"Due date set to {dueDate}");
    }

    public void AddComment(User user, string message)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Comment cannot be empty.", nameof(message));

        var comment = new Comment(user.Id, Id, message);
        Comments.Add(comment);

        AddHistory($"Comment added by {user.Name}");
    }

    private void AddHistory(string action)
    {
        History.Add(new TaskHistory(action, null, null));
    }
}
