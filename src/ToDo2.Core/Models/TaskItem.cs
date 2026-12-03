using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ToDo2.Core.Models;

/// <summary>
/// Tarefa exibida e persistida pelo aplicativo.
/// </summary>
public sealed class TaskItem : INotifyPropertyChanged
{
    private string _title = string.Empty;
    private string _category = TaskCategories.Default;
    private DateTime? _dueDate;
    private bool _isCompleted;

    public Guid Id { get; init; } = Guid.NewGuid();

    public string Title
    {
        get => _title;
        set => Set(ref _title, value ?? string.Empty);
    }

    public string Category
    {
        get => _category;
        set => Set(ref _category, value ?? TaskCategories.Default);
    }

    public DateTime? DueDate
    {
        get => _dueDate;
        set
        {
            if (Set(ref _dueDate, value))
            {
                OnPropertyChanged(nameof(MetaText));
            }
        }
    }

    public bool IsCompleted
    {
        get => _isCompleted;
        set
        {
            if (Set(ref _isCompleted, value))
            {
                OnPropertyChanged(nameof(StatusText));
            }
        }
    }

    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    /// <summary>Texto do botão de conclusão, atualizado quando o estado muda.</summary>
    public string StatusText => IsCompleted ? "Reabrir" : "Concluir";

    /// <summary>Categoria e prazo em uma única linha para a lista.</summary>
    public string MetaText =>
        string.Join(" · ", Category, DueDate?.ToString("dd/MM/yyyy") ?? "Sem prazo");

    public event PropertyChangedEventHandler? PropertyChanged;

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged(string? propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
