namespace TaskManager.API.DTOs;

public class TaskHistoryDto
{
    public Guid Id { get; set; }
    public string? Action { get; set; }
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
