namespace TaskManager.Domain.Entities;

public class Team
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Name { get; private set; }

    public HashSet<User> Members { get; private set; } = new();
    public List<Project> Projects { get; private set; } = new();

    public Team(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Team name cannot be empty.", nameof(name));

        Name = name;
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Team name cannot be empty.", nameof(newName));

        Name = newName;
    }

    public void AddMember(User user)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        Members.Add(user);
    }

    public void RemoveMember(User user)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        Members.Remove(user);
    }

    public void AddProject(Project project)
    {
        if (project == null)
            throw new ArgumentNullException(nameof(project));

        Projects.Add(project);
    }
}
