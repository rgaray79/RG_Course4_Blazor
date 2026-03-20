using RG_Course4_Blazor.Models;

namespace RG_Course4_Blazor.Services
{
    public class TaskService : ITaskService
    {
        private readonly List<TaskItem> _tasks = new();
        private int _nextId = 1;

        public Task<List<TaskItem>> GetTasksAsync()
        {
            return Task.FromResult(_tasks);
        }

        public Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            return Task.FromResult(task);
        }

        public Task AddTaskAsync(TaskItem task)
        {
            task.Id = _nextId++;
            _tasks.Add(task);
            return Task.CompletedTask;
        }

        public Task UpdateTaskAsync(TaskItem task)
        {
            var existing = _tasks.FirstOrDefault(t => t.Id == task.Id);
            if (existing != null)
            {
                existing.Name = task.Name;
                existing.Description = task.Description;
                existing.IsCompleted = task.IsCompleted;
            }
            return Task.CompletedTask;
        }

        public Task DeleteTaskAsync(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
                _tasks.Remove(task);

            return Task.CompletedTask;
        }
    }
}