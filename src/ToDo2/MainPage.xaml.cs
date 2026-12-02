using ToDo2.Core.Models;
using ToDo2.Core.Services;
using ToDo2.Services;

namespace ToDo2;

public partial class MainPage : ContentPage
{
    private readonly TaskService _service;

    public MainPage()
    {
        InitializeComponent();

        _service = new TaskService(new PreferencesTaskStore());

        BindingContext = _service;
        taskCollectionView.ItemsSource = _service.Tasks;

        categoryPicker.ItemsSource = TaskCategories.All.ToList();
        categoryPicker.SelectedItem = TaskCategories.Default;

        dueDatePicker.MinimumDate = DateTime.Today;
        dueDatePicker.Date = DateTime.Today;

        RefreshSummary();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshSummary();
    }

    private async void OnAddTaskClicked(object? sender, EventArgs e)
    {
        try
        {
            _service.Add(
                taskEntry.Text,
                categoryPicker.SelectedItem as string,
                dueDatePicker.Date);

            taskEntry.Text = string.Empty;
            RefreshSummary();
        }
        catch (ArgumentException ex)
        {
            await DisplayAlertAsync("Não foi possível adicionar", ex.Message, "OK");
        }
    }

    private void OnToggleTaskClicked(object? sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not TaskItem task)
        {
            return;
        }

        _service.ToggleCompleted(task.Id);
        RefreshSummary();
    }

    private void OnDeleteTaskClicked(object? sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not TaskItem task)
        {
            return;
        }

        _service.Delete(task.Id);
        RefreshSummary();
    }

    private void RefreshSummary()
    {
        summaryLabel.Text =
            $"{_service.PendingCount} pendente(s) · {_service.CompletedCount} concluída(s)";
        emptyLabel.IsVisible = _service.Tasks.Count == 0;
    }
}
