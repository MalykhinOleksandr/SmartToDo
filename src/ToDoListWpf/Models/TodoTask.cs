using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ToDoListWpf.Models;

public class TodoTask : INotifyPropertyChanged
{
    private string _title = string.Empty;
    private string _description = string.Empty;
    private DateTime _dueDate = DateTime.Today;
    private TaskPriority _priority = TaskPriority.Medium;
    private TodoStatus _status = TodoStatus.Planned;

    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title
    {
        get => _title;
        set => SetField(ref _title, value);
    }

    public string Description
    {
        get => _description;
        set => SetField(ref _description, value);
    }

    public DateTime DueDate
    {
        get => _dueDate;
        set => SetField(ref _dueDate, value);
    }

    public TaskPriority Priority
    {
        get => _priority;
        set => SetField(ref _priority, value);
    }

    public TodoStatus Status
    {
        get => _status;
        set => SetField(ref _status, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
