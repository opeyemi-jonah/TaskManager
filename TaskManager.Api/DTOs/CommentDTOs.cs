namespace TaskManager.API.DTOs;

public class CommentDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string? Message { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class CreateCommentDto
{
    public Guid UserId { get; set; }
    public string? Message { get; set; }
}
