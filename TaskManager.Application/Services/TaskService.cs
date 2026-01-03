using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.Services;

public class TaskService
{
    private readonly ITaskRepository _tasks;
    private readonly IUserRepository _users;
    private readonly IProjectRepository _projects;
    private readonly ICommentRepository _comments;
    private readonly ITaskHistoryRepository _history;

    public TaskService(
        ITaskRepository tasks,
        IUserRepository users,
        IProjectRepository projects,
        ICommentRepository comments,
        ITaskHistoryRepository history)
    {
        _tasks = tasks;
        _users = users;
        _projects = projects;
        _comments = comments;
        _history = history;
    }

    public Task<Task_?> GetByIdAsync(Guid id) =>
        _tasks.GetByIdAsync(id);

    public Task<IEnumerable<Task_>> GetAllAsync() =>
        _tasks.GetAllAsync();

    public Task<Task_> AddAsync(Task_ task) =>
        _tasks.AddAsync(task);

    public Task<Task_> UpdateAsync(Task_ task) =>
        _tasks.UpdateAsync(task);

    public Task<bool> DeleteAsync(Guid id) =>
        _tasks.DeleteAsync(id);

    public async Task<Task_> AssignAsync(Guid taskId, Guid userId)
    {
        var task = await _tasks.GetByIdAsync(taskId);
        var user = await _users.GetByIdAsync(userId);

        if (task == null || user == null)
            return null;

        task.AssignTo(user);
        await _tasks.UpdateAsync(task);
        return task;

    }

    public async Task<bool> ChangeStatusAsync(Guid taskId, TaskStatus_ status)
    {
        var task = await _tasks.GetByIdAsync(taskId);
        if (task == null)
            return false;

        task.ChangeStatus(status);
        await _tasks.UpdateAsync(task);
        return true;
    }

    public async Task<Task_> ChangePriorityAsync(Guid taskId, TaskPriority priority)
    {
        var task = await _tasks.GetByIdAsync(taskId);
        if (task == null)
            return null;

        task.ChangePriority(priority);
        await _tasks.UpdateAsync(task);
        return task;
    }

    public async Task<Task_> AddCommentAsync(Guid taskId, Guid userId, string message)
    {
        var task = await _tasks.GetByIdAsync(taskId);
        var user = await _users.GetByIdAsync(userId);

        if (task == null || user == null)
            return null;

        task.AddComment(user, message);
        await _tasks.UpdateAsync(task);
        return task;
    }
}
