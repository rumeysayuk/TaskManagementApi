using TaskManagementApi.Domain.Entities;

namespace TaskManagementApi.Application.Interfaces;

public interface ITaskRepository
{
    Task<List<TaskItem>> GetAllAsync();
    Task<TaskItem?> GetByIdAsync(string id);
    Task CreateAsync(TaskItem task);
    Task UpdateAsync(string id, TaskItem task);
    Task DeleteAsync(string id);
}