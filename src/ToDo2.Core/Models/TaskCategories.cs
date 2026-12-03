namespace ToDo2.Core.Models;

/// <summary>Categorias disponíveis no formulário de nova tarefa.</summary>
public static class TaskCategories
{
    public const string Default = "Geral";

    public static IReadOnlyList<string> All { get; } = new[]
    {
        Default,
        "Trabalho",
        "Pessoal",
        "Estudos",
        "Saúde",
    };

    /// <summary>Usa a categoria padrão quando o valor vier vazio.</summary>
    public static string Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? Default : value.Trim();
}
