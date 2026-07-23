using MongoDB.Driver;
using TaskManagementApi.Application.Interfaces;
using TaskManagementApi.Domain.Entities;
using TaskManagementApi.Infrastructure.Data;

namespace TaskManagementApi.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly IMongoCollection<TaskItem> _tasks;

    public TaskRepository(MongoDbContext context)
    {
        _tasks = context.GetCollection<TaskItem>("Tasks");
    }

    public async Task<List<TaskItem>> GetAllAsync()
    {
        return await _tasks.Find(_ => true).ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(string id)
    {
        return await _tasks.Find(t => t.Id == id).FirstOrDefaultAsync();
    }

    public async Task CreateAsync(TaskItem task)
    {
        await _tasks.InsertOneAsync(task);
    }

    public async Task UpdateAsync(string id, TaskItem task)
    {
        await _tasks.ReplaceOneAsync(t => t.Id == id, task);
    }

    public async Task DeleteAsync(string id)
    {
        await _tasks.DeleteOneAsync(t => t.Id == id);
    }
}