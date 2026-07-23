using TaskManagementApi.Application.Interfaces;
using TaskManagementApi.Domain.Entities;

namespace TaskManagementApi.Application.Services;

public class TaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<TaskItem>> GetAllTasksAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<TaskItem?> GetTaskByIdAsync(string id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<TaskItem> CreateTaskAsync(string title, string? description, DateTime? dueDate)
    {
        var task = new TaskItem
        {
            Title = title,
            Description = description,
            DueDate = dueDate
        };

        await _repository.CreateAsync(task);
        return task;
    }

    public async Task<bool> UpdateTaskAsync(string id, TaskItem updatedTask)
    {
        var existingTask = await _repository.GetByIdAsync(id);
        if (existingTask is null)
            return false;

        await _repository.UpdateAsync(id, updatedTask);
        return true;
    }

    public async Task<bool> DeleteTaskAsync(string id)
    {
        var existingTask = await _repository.GetByIdAsync(id);
        if (existingTask is null)
            return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}