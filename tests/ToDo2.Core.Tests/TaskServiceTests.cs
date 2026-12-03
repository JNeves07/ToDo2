using ToDo2.Core.Models;
using ToDo2.Core.Services;

namespace ToDo2.Core.Tests;

public sealed class TaskServiceTests
{
    [Fact]
    public void Add_TrimsTitleAndPersists()
    {
        var store = new MemoryStore();
        var service = new TaskService(store);

        var task = service.Add(
            "  Comprar leite  ",
            "  Estudos  ",
            new DateTime(2026, 12, 10, 18, 30, 0));

        Assert.Equal("Comprar leite", task.Title);
        Assert.Equal("Estudos", task.Category);
        Assert.Equal(new DateTime(2026, 12, 10), task.DueDate);
        Assert.Single(service.Tasks);
        Assert.Equal(1, store.SaveCount);
        Assert.Equal("Comprar leite", Assert.Single(store.Saved).Title);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Add_Throws_WhenTitleIsBlank(string? title)
    {
        var service = new TaskService(new MemoryStore());

        Assert.Throws<ArgumentException>(() => service.Add(title));
        Assert.Empty(service.Tasks);
    }

    [Fact]
    public void Add_Throws_WhenTitleIsTooLong()
    {
        var service = new TaskService(new MemoryStore());
        var title = new string('a', TaskService.MaxTitleLength + 1);

        Assert.Throws<ArgumentException>(() => service.Add(title));
        Assert.Empty(service.Tasks);
    }

    [Fact]
    public void Add_AcceptsTitleAtTheLimit()
    {
        var service = new TaskService(new MemoryStore());
        var title = new string('a', TaskService.MaxTitleLength);

        var task = service.Add(title);

        Assert.Equal(title, task.Title);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Add_UsesDefaultCategory_WhenCategoryIsBlank(string? category)
    {
        var service = new TaskService(new MemoryStore());

        var task = service.Add("Estudar", category);

        Assert.Equal(TaskCategories.Default, task.Category);
    }

    [Fact]
    public void ToggleCompleted_UpdatesStateAndCounts()
    {
        var store = new MemoryStore();
        var service = new TaskService(store);
        var task = service.Add("Revisar PR");

        Assert.Equal(1, service.PendingCount);
        Assert.Equal(0, service.CompletedCount);

        Assert.True(service.ToggleCompleted(task.Id));
        Assert.True(task.IsCompleted);
        Assert.Equal(0, service.PendingCount);
        Assert.Equal(1, service.CompletedCount);
        Assert.True(store.Saved.Single().IsCompleted);

        Assert.True(service.ToggleCompleted(task.Id));
        Assert.False(task.IsCompleted);
        Assert.Equal(1, service.PendingCount);
    }

    [Fact]
    public void ToggleCompleted_ReturnsFalse_ForUnknownId()
    {
        var service = new TaskService(new MemoryStore());

        Assert.False(service.ToggleCompleted(Guid.NewGuid()));
    }

    [Fact]
    public void Delete_RemovesTaskAndPersists()
    {
        var store = new MemoryStore();
        var service = new TaskService(store);
        var task = service.Add("Lavar a louça");

        Assert.True(service.Delete(task.Id));

        Assert.Empty(service.Tasks);
        Assert.Empty(store.Saved);
        Assert.Equal(2, store.SaveCount);
    }

    [Fact]
    public void Delete_ReturnsFalse_ForUnknownId()
    {
        var service = new TaskService(new MemoryStore());

        Assert.False(service.Delete(Guid.NewGuid()));
    }

    [Fact]
    public void Constructor_LoadsExistingTasks()
    {
        var existing = new TaskItem { Title = "Tarefa antiga", Category = "Trabalho" };
        var service = new TaskService(new MemoryStore(existing));

        Assert.Same(existing, Assert.Single(service.Tasks));
        Assert.Equal(1, service.PendingCount);
    }

    [Fact]
    public void TaskItem_NotifiesStatusText_WhenCompletedChanges()
    {
        var task = new TaskItem { Title = "Publicar" };
        var changed = new List<string?>();
        task.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        task.IsCompleted = true;

        Assert.Contains(nameof(TaskItem.IsCompleted), changed);
        Assert.Contains(nameof(TaskItem.StatusText), changed);
        Assert.Equal("Reabrir", task.StatusText);
    }

    [Fact]
    public void TaskItem_NotifiesMetaText_WhenDueDateChanges()
    {
        var task = new TaskItem { Title = "Entregar", Category = "Estudos" };
        var changed = new List<string?>();
        task.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        task.DueDate = new DateTime(2026, 12, 15);

        Assert.Contains(nameof(TaskItem.DueDate), changed);
        Assert.Contains(nameof(TaskItem.MetaText), changed);
        Assert.Contains("15/12/2026", task.MetaText);
    }

    private sealed class MemoryStore : ITaskStore
    {
        private readonly List<TaskItem> _tasks;

        public MemoryStore(params TaskItem[] tasks) => _tasks = tasks.ToList();

        public int SaveCount { get; private set; }

        public IReadOnlyList<TaskItem> Saved => _tasks;

        public IReadOnlyList<TaskItem> Load() => _tasks;

        public void Save(IEnumerable<TaskItem> tasks)
        {
            _tasks.Clear();
            _tasks.AddRange(tasks.Select(Clone));
            SaveCount++;
        }

        private static TaskItem Clone(TaskItem task) => new()
        {
            Id = task.Id,
            Title = task.Title,
            Category = task.Category,
            DueDate = task.DueDate,
            IsCompleted = task.IsCompleted,
            CreatedAt = task.CreatedAt,
        };
    }
}
