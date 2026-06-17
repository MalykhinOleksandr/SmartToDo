using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using ToDoListWpf.Models;
using ToDoListWpf.Services;

namespace ToDoListWpf.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly TaskFileStorage _storage;
    private TodoTask? _selectedTask;
    private string _searchText = string.Empty;
    private string _statusFilter = "All";
    private string _priorityFilter = "All";
    private string _sortBy = "DueDate";
    private string _language = "uk";
    private string _theme = "Light";
    private IReadOnlyList<OptionItem> _languageValues = [];
    private IReadOnlyList<OptionItem> _themeValues = [];
    private IReadOnlyList<OptionItem> _priorityFilterValues = [];
    private IReadOnlyList<OptionItem> _statusFilterValues = [];
    private IReadOnlyList<OptionItem> _sortValues = [];

    public MainViewModel()
    {
        string dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tasks.json");
        _storage = new TaskFileStorage(dataPath);

        RefreshOptions();

        // ICollectionView gives the table search, filtering and sorting without changing the saved list.
        Tasks = new ObservableCollection<TodoTask>(_storage.Load());
        TasksView = CollectionViewSource.GetDefaultView(Tasks);
        TasksView.Filter = FilterTask;
        ApplySorting();

        if (Tasks.Count == 0)
        {
            AddSampleTasks();
        }
    }

    public ObservableCollection<TodoTask> Tasks { get; }

    public ICollectionView TasksView { get; }

    public TodoTask? SelectedTask
    {
        get => _selectedTask;
        set
        {
            _selectedTask = value;
            OnPropertyChanged();
        }
    }

    public string NewTitle { get; set; } = string.Empty;

    public string NewDescription { get; set; } = string.Empty;

    public DateTime NewDueDate { get; set; } = DateTime.Today;

    public TaskPriority NewPriority { get; set; } = TaskPriority.Medium;

    public TodoStatus NewStatus { get; set; } = TodoStatus.Planned;

    public Array PriorityValues => Enum.GetValues(typeof(TaskPriority));

    public Array StatusValues => Enum.GetValues(typeof(TodoStatus));

    public IReadOnlyList<OptionItem> LanguageValues
    {
        get => _languageValues;
        private set
        {
            _languageValues = value;
            OnPropertyChanged();
        }
    }

    public IReadOnlyList<OptionItem> ThemeValues
    {
        get => _themeValues;
        private set
        {
            _themeValues = value;
            OnPropertyChanged();
        }
    }

    public IReadOnlyList<OptionItem> PriorityFilterValues
    {
        get => _priorityFilterValues;
        private set
        {
            _priorityFilterValues = value;
            OnPropertyChanged();
        }
    }

    public IReadOnlyList<OptionItem> StatusFilterValues
    {
        get => _statusFilterValues;
        private set
        {
            _statusFilterValues = value;
            OnPropertyChanged();
        }
    }

    public IReadOnlyList<OptionItem> SortValues
    {
        get => _sortValues;
        private set
        {
            _sortValues = value;
            OnPropertyChanged();
        }
    }

    public string AppTitle => T("To-Do List", "Список задач");

    public string AppSubtitle => T("Plan, track and finish your daily tasks.", "Плануйте, відстежуйте та завершуйте щоденні задачі.");

    public string SettingsText => T("Settings", "Налаштування");

    public string ThemeText => T("Theme", "Тема");

    public string LanguageText => T("Language", "Мова");

    public string SearchTextLabel => T("Search", "Пошук");

    public string SearchPlaceholder => T("Search by title or description", "Пошук за назвою або описом");

    public string StatusFilterText => T("Status", "Статус");

    public string PriorityFilterText => T("Priority", "Пріоритет");

    public string SortText => T("Sort by", "Сортувати за");

    public string NewTaskText => T("New task", "Нова задача");

    public string TitleText => T("Title", "Назва");

    public string DescriptionText => T("Description", "Опис");

    public string DueDateText => T("Due date", "Дата виконання");

    public string AddTaskText => T("Add task", "Додати задачу");

    public string ClearFormText => T("Clear form", "Очистити форму");

    public string SelectedTaskText => T("Selected task", "Вибрана задача");

    public string SaveChangesText => T("Save changes", "Зберегти зміни");

    public string DeleteSelectedText => T("Delete selected", "Видалити вибране");

    public string FooterText => T("Data is stored in a local JSON file. No database is used.", "Дані зберігаються у локальному JSON-файлі. База даних не використовується.");

    public string TitleHeader => TitleText;

    public string DescriptionHeader => DescriptionText;

    public string DueDateHeader => DueDateText;

    public string PriorityHeader => PriorityFilterText;

    public string StatusHeader => StatusFilterText;

    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            OnPropertyChanged();
            TasksView.Refresh();
        }
    }

    public string StatusFilter
    {
        get => _statusFilter;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            _statusFilter = value;
            OnPropertyChanged();
            TasksView.Refresh();
        }
    }

    public string PriorityFilter
    {
        get => _priorityFilter;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            _priorityFilter = value;
            OnPropertyChanged();
            TasksView.Refresh();
        }
    }

    public string SortBy
    {
        get => _sortBy;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            _sortBy = value;
            OnPropertyChanged();
            ApplySorting();
        }
    }

    public string Language
    {
        get => _language;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || _language == value)
            {
                return;
            }

            _language = value;
            OnPropertyChanged();
            RefreshOptions();
            RefreshLocalizedText();
        }
    }

    public string Theme
    {
        get => _theme;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || _theme == value)
            {
                return;
            }

            _theme = value;
            OnPropertyChanged();
            RefreshOptions();
            ThemeChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public event EventHandler? LanguageChanged;

    public event EventHandler? ThemeChanged;

    public void AddTask()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
        {
            MessageBox.Show(T("Enter a task title.", "Введіть назву задачі."), T("Validation", "Перевірка"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var task = new TodoTask
        {
            Title = NewTitle.Trim(),
            Description = NewDescription.Trim(),
            DueDate = NewDueDate,
            Priority = NewPriority,
            Status = NewStatus
        };

        Tasks.Add(task);
        SelectedTask = task;
        SaveTasks();
        TasksView.Refresh();
    }

    public void UpdateSelectedTask()
    {
        if (SelectedTask is null)
        {
            MessageBox.Show(T("Select a task to update.", "Виберіть задачу для оновлення."), T("Validation", "Перевірка"), MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (string.IsNullOrWhiteSpace(SelectedTask.Title))
        {
            MessageBox.Show(T("Task title cannot be empty.", "Назва задачі не може бути порожньою."), T("Validation", "Перевірка"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        SaveTasks();
        TasksView.Refresh();
    }

    public void DeleteSelectedTask()
    {
        if (SelectedTask is null)
        {
            MessageBox.Show(T("Select a task to delete.", "Виберіть задачу для видалення."), T("Validation", "Перевірка"), MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        Tasks.Remove(SelectedTask);
        SelectedTask = null;
        SaveTasks();
    }

    public void ClearForm()
    {
        NewTitle = string.Empty;
        NewDescription = string.Empty;
        NewDueDate = DateTime.Today;
        NewPriority = TaskPriority.Medium;
        NewStatus = TodoStatus.Planned;

        OnPropertyChanged(nameof(NewTitle));
        OnPropertyChanged(nameof(NewDescription));
        OnPropertyChanged(nameof(NewDueDate));
        OnPropertyChanged(nameof(NewPriority));
        OnPropertyChanged(nameof(NewStatus));
    }

    private bool FilterTask(object item)
    {
        if (item is not TodoTask task)
        {
            return false;
        }

        bool matchesSearch = string.IsNullOrWhiteSpace(SearchText)
            || task.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
            || task.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase);

        bool matchesStatus = StatusFilter == "All" || task.Status.ToString() == StatusFilter;
        bool matchesPriority = PriorityFilter == "All" || task.Priority.ToString() == PriorityFilter;

        return matchesSearch && matchesStatus && matchesPriority;
    }

    private void ApplySorting()
    {
        TasksView.SortDescriptions.Clear();

        string propertyName = SortBy switch
        {
            "Title" => nameof(TodoTask.Title),
            "Priority" => nameof(TodoTask.Priority),
            "Status" => nameof(TodoTask.Status),
            _ => nameof(TodoTask.DueDate)
        };

        TasksView.SortDescriptions.Add(new SortDescription(propertyName, ListSortDirection.Ascending));
    }

    private void RefreshOptions()
    {
        LanguageValues =
        [
            new OptionItem("uk", "Українська"),
            new OptionItem("en", "English")
        ];

        ThemeValues =
        [
            new OptionItem("Light", T("Light", "Світла")),
            new OptionItem("Dark", T("Dark", "Темна"))
        ];

        PriorityFilterValues =
        [
            new OptionItem("All", T("All priorities", "Усі пріоритети")),
            new OptionItem("Low", T("Low", "Низький")),
            new OptionItem("Medium", T("Medium", "Середній")),
            new OptionItem("High", T("High", "Високий"))
        ];

        StatusFilterValues =
        [
            new OptionItem("All", T("All statuses", "Усі статуси")),
            new OptionItem("Planned", T("Planned", "Заплановано")),
            new OptionItem("InProgress", T("In progress", "У процесі")),
            new OptionItem("Done", T("Done", "Виконано"))
        ];

        SortValues =
        [
            new OptionItem("DueDate", DueDateText),
            new OptionItem("Title", TitleText),
            new OptionItem("Priority", PriorityFilterText),
            new OptionItem("Status", StatusFilterText)
        ];
    }

    private void RefreshLocalizedText()
    {
        foreach (string propertyName in new[]
        {
            nameof(AppTitle),
            nameof(AppSubtitle),
            nameof(SettingsText),
            nameof(ThemeText),
            nameof(LanguageText),
            nameof(SearchTextLabel),
            nameof(SearchPlaceholder),
            nameof(StatusFilterText),
            nameof(PriorityFilterText),
            nameof(SortText),
            nameof(NewTaskText),
            nameof(TitleText),
            nameof(DescriptionText),
            nameof(DueDateText),
            nameof(AddTaskText),
            nameof(ClearFormText),
            nameof(SelectedTaskText),
            nameof(SaveChangesText),
            nameof(DeleteSelectedText),
            nameof(FooterText),
            nameof(TitleHeader),
            nameof(DescriptionHeader),
            nameof(DueDateHeader),
            nameof(PriorityHeader),
            nameof(StatusHeader)
        })
        {
            OnPropertyChanged(propertyName);
        }

        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    private void SaveTasks()
    {
        _storage.Save(Tasks);
    }

    private void AddSampleTasks()
    {
        Tasks.Add(new TodoTask
        {
            Title = "Підготувати звіт з практики",
            Description = "Описати вступ, постановку задачі, тестування та висновки.",
            DueDate = DateTime.Today.AddDays(2),
            Priority = TaskPriority.High,
            Status = TodoStatus.InProgress
        });

        Tasks.Add(new TodoTask
        {
            Title = "Перевірити To-Do застосунок",
            Description = "Перевірити додавання, редагування, видалення, пошук, фільтрацію та сортування.",
            DueDate = DateTime.Today.AddDays(4),
            Priority = TaskPriority.Medium,
            Status = TodoStatus.Planned
        });

        SaveTasks();
    }

    private string T(string english, string ukrainian)
    {
        return Language == "en" ? english : ukrainian;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
