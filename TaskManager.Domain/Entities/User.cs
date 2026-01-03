namespace TaskManager.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        public string Name { get; private set; }
        public string Email { get; private set; }

        public List<Team> Teams { get; private set; } = new();
        public List<Task_> AssignedTasks { get; private set; } = new();

        // Constructor enforces invariants
        public User(string name, string email)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Email = email ?? throw new ArgumentNullException(nameof(email));
        }
    }

}
