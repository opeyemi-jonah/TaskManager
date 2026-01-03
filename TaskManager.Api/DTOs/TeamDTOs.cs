namespace TaskManager.API.DTOs;

public class TeamDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public List<UserDto>? Members { get; set; }
}

public class CreateTeamDto
{
    public string? Name { get; set; }
}

public class UpdateTeamDto
{
    public string? Name { get; set; }
}
