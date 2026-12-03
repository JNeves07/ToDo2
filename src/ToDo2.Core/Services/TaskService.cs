using System.Collections.ObjectModel;
using ToDo2.Core.Models;

namespace ToDo2.Core.Services;

/// <summary>
/// Regras de negócio da lista de tarefas, independentes da interface.
/// </summary>
public sealed class TaskService
{
    public const int MaxTitleLength = 120;

    private readonly ITaskStore _store;

    public TaskService(ITaskStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        Tasks = new ObservableCollection<TaskItem>(store.Load());
    }

    public ObservableCollection<TaskItem> Tasks { get; }

    public int PendingCount => Tasks.Count(task => !task.IsCompleted);

    public int CompletedCount => Tasks.Count(task => task.IsCompleted);

    public TaskItem Add(string? title, string? category = null, DateTime? dueDate = null)
    {
        var normalizedTitle = ValidateTitle(title);

        var task = new TaskItem
        {
            Title = normalizedTitle,
            Category = TaskCategories.Normalize(category),
            DueDate = dueDate?.Date,
        };

        Tasks.Add(task);
        Persist();
        return task;
    }

    public bool ToggleCompleted(Guid id)
    {
        var task = Find(id);
        if (task is null)
        {
            return false;
        }

        task.IsCompleted = !task.IsCompleted;
        Persist();
        return true;
    }

    public bool Delete(Guid id)
    {
        var task = Find(id);
        if (task is null)
        {
            return false;
        }

        Tasks.Remove(task);
        Persist();
        return true;
    }

    private TaskItem? Find(Guid id) => Tasks.FirstOrDefault(task => task.Id == id);

    private void Persist() => _store.Save(Tasks);

    private static string ValidateTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Informe um título para a tarefa.", nameof(title));
        }

        var normalized = title.Trim();
        if (normalized.Length > MaxTitleLength)
        {
            throw new ArgumentException(
                $"O título deve ter no máximo {MaxTitleLength} caracteres.",
                nameof(title));
        }

        return normalized;
    }
}
