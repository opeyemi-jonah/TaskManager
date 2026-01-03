using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services;

public class UserService
{
    private readonly IUserRepository _users;

    public UserService(IUserRepository users)
    {
        _users = users;
    }

    public Task<User?> GetByIdAsync(Guid id) =>
        _users.GetByIdAsync(id);

    public Task<IEnumerable<User>> GetAllAsync() =>
        _users.GetAllAsync();

    public Task<User> AddAsync(User user) =>
        _users.AddAsync(user);

    public Task<User> UpdateAsync(User user) =>
        _users.UpdateAsync(user);

    public Task<bool> DeleteAsync(Guid id) =>
        _users.DeleteAsync(id);
}
