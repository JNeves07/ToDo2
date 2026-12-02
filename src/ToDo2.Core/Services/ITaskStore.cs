using ToDo2.Core.Models;

namespace ToDo2.Core.Services;

/// <summary>Contrato de persistência das tarefas.</summary>
public interface ITaskStore
{
    IReadOnlyList<TaskItem> Load();

    void Save(IEnumerable<TaskItem> tasks);
}
