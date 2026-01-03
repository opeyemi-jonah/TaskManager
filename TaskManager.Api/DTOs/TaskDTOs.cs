using TaskManager.Domain.Enums;

namespace TaskManager.API.DTOs;

public class TaskDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public System.Threading.Tasks.TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public Guid ProjectId { get; set; }
    public Guid? AssigneeId { get; set; }
    public DateTimeOffset? DueDate { get; set; }
}

public class CreateTaskDto
{
    public string Title { get; set; }
    public string? Description { get; set; }
    public Guid ProjectId { get; set; }
}

public class UpdateTaskDto
{
    public string Title { get; set; }
    public string? Description { get; set; }
    public System.Threading.Tasks.TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public Guid? AssigneeId { get; set; }
    public DateTimeOffset? DueDate { get; set; }
}
