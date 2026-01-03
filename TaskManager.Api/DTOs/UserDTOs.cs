namespace TaskManager.API.DTOs;

public class UserDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
}

public class CreateUserDto
{
    public string? Name { get; set; }
    public string? Email { get; set; }
}

public class UpdateUserDto
{
    public string? Name { get; set; }
    public string? Email { get; set; }
}
