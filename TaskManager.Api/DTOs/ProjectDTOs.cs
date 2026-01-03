namespace TaskManager.API.DTOs;

public class ProjectDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public Guid TeamId { get; set; }
    public Guid? OwnerId { get; set; }
}

public class CreateProjectDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public Guid TeamId { get; set; }
}

public class UpdateProjectDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
}
