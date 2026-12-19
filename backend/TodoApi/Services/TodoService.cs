using TodoApi.Models;

namespace TodoApi.Services;

public class TodoService
{
    private readonly List<TodoItem> _todos = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public TodoService()
    {
        // Two sample tasks so the list isn't empty at the start
        Add(new TodoRequest { Title = "Learn .NET Web API", Priority = "High" });
        Add(new TodoRequest { Title = "Build the JavaScript frontend" });
    }

    public List<TodoItem> GetAll()
    {
        lock (_lock) return _todos.ToList();
    }

    public TodoItem? GetById(int id)
    {
        lock (_lock) return _todos.FirstOrDefault(t => t.Id == id);
    }

    public TodoItem Add(TodoRequest request)
    {
        lock (_lock)
        {
            var todo = new TodoItem
            {
                Id = _nextId++,
                Title = request.Title.Trim(),
                Description = request.Description,
                IsCompleted = request.IsCompleted,
                Priority = request.Priority,
                DueDate = request.DueDate
            };
            _todos.Add(todo);
            return todo;
        }
    }

    public TodoItem? Update(int id, TodoRequest request)
    {
        lock (_lock)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return null;

            todo.Title = request.Title.Trim();
            todo.Description = request.Description;
            todo.IsCompleted = request.IsCompleted;
            todo.Priority = request.Priority;
            todo.DueDate = request.DueDate;
            return todo;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return false;
            _todos.Remove(todo);
            return true;
        }
    }

    public TodoItem? ToggleComplete(int id)
    {
        lock (_lock)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return null;
            todo.IsCompleted = !todo.IsCompleted;
            return todo;
        }
    }

    public List<TodoItem> GetByStatus(bool completed)
    {
        lock (_lock) return _todos.Where(t => t.IsCompleted == completed).ToList();
    }

    public List<TodoItem> Search(string keyword)
    {
        lock (_lock)
        {
            return _todos.Where(t =>
                t.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                (t.Description != null && t.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }
    }

    public object GetStats()
    {
        lock (_lock)
        {
            return new
            {
                Total = _todos.Count,
                Completed = _todos.Count(t => t.IsCompleted),
                Pending = _todos.Count(t => !t.IsCompleted),
                HighPriority = _todos.Count(t => t.Priority == "High" && !t.IsCompleted)
            };
        }
    }
}