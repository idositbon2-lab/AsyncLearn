using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ViewModels;

public class TasksViewModel : BaseViewModel
{
    private int _taskCounter = 0;
    private int _completedTasksCount = 0;

    public ObservableCollection<TaskItemViewModel> Tasks { get; } = new();

    public int CompletedTasksCount
    {
        get => _completedTasksCount;
        set
        {
            if (_completedTasksCount != value)
            {
                _completedTasksCount = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand StartTaskCommand { get; }
    public ICommand ClearAllCommand { get; }

    public TasksViewModel()
    {
        Title = "משימות דינאמיות אסינכרוניות";
        StartTaskCommand = new Command(async () => await StartNewTaskAsync());
        ClearAllCommand = new Command(async () => await ClearAllTasksAsync());
    }

    private async Task StartNewTaskAsync()
    {
        _taskCounter++;
        var newTask = new TaskItemViewModel(_taskCounter);
        Tasks.Add(newTask);

        bool isCompleted = await newTask.RunAsync();
        if (isCompleted)
        {
            CompletedTasksCount++;
        }
    }

    private async Task ClearAllTasksAsync()
    {
        if (Tasks.Count == 0) return;

        bool confirm = await ShowConfirmAsync("ניקוי רשימה", "האם אתה בטוח שברצונך לנקות את כל המשימות מהרשימה?", "כן", "ביטול");
        if (confirm)
        {
            Tasks.Clear();
        }
    }
}