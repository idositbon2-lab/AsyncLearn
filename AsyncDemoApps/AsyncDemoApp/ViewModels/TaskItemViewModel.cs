using System.Windows.Input;

namespace ViewModels;

public class TaskItemViewModel : BaseViewModel
{
    private readonly CancellationTokenSource _cts = new();
    private double _progress;
    private string _statusText = string.Empty;
    private bool _isCancelEnabled = true;

    public int TaskId { get; }

    public double Progress
    {
        get => _progress;
        set
        {
            if (_progress != value)
            {
                _progress = value;
                OnPropertyChanged();
            }
        }
    }

    public string StatusText
    {
        get => _statusText;
        set
        {
            if (_statusText != value)
            {
                _statusText = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsCancelEnabled
    {
        get => _isCancelEnabled;
        set
        {
            if (_isCancelEnabled != value)
            {
                _isCancelEnabled = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand CancelCommand { get; }

    public TaskItemViewModel(int taskId)
    {
        TaskId = taskId;
        StatusText = $"משימה #{TaskId} - ממתינה להתחלה...";
        CancelCommand = new Command(CancelTask);
    }

    private void CancelTask()
    {
        if (IsCancelEnabled && !_cts.IsCancellationRequested)
        {
            IsCancelEnabled = false;
            _cts.Cancel();
        }
    }

    public async Task<bool> RunAsync()
    {
        try
        {
            for (int i = 1; i <= 100; i++)
            {
                if (_cts.Token.IsCancellationRequested)
                {
                    StatusText = $"משימה #{TaskId} - cancelled";
                    return false;
                }

                Progress = i / 100.0;
                StatusText = $"משימה #{TaskId}: {i}%";
                await Task.Delay(50);
            }

            IsCancelEnabled = false;
            StatusText = $"משימה #{TaskId} - הושלמה בהצלחה!";
            return true;
        }
        finally
        {
            _cts.Dispose();
        }
    }
}