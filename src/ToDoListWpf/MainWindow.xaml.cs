using System.Windows;
using System.Windows.Media;
using ToDoListWpf.ViewModels;

namespace ToDoListWpf;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;

        _viewModel.LanguageChanged += (_, _) => ApplyColumnHeaders();
        _viewModel.ThemeChanged += (_, _) => ApplyTheme();

        ApplyTheme();
        ApplyColumnHeaders();
    }

    private void AddTask_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.AddTask();
    }

    private void ClearForm_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.ClearForm();
    }

    private void UpdateTask_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.UpdateSelectedTask();
    }

    private void DeleteTask_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.DeleteSelectedTask();
    }

    private void ApplyColumnHeaders()
    {
        TitleColumn.Header = _viewModel.TitleHeader;
        DescriptionColumn.Header = _viewModel.DescriptionHeader;
        DueDateColumn.Header = _viewModel.DueDateHeader;
        PriorityColumn.Header = _viewModel.PriorityHeader;
        StatusColumn.Header = _viewModel.StatusHeader;
    }

    private void ApplyTheme()
    {
        if (_viewModel.Theme == "Dark")
        {
            SetBrush("AppBrush", "#111827");
            SetBrush("HeaderBrush", "#0F172A");
            SetBrush("CardBrush", "#1F2937");
            SetBrush("InputBrush", "#111827");
            SetBrush("ControlBrush", "#F8FAFC");
            SetBrush("ControlTextBrush", "#172033");
            SetBrush("TableHeaderBrush", "#162033");
            SetBrush("AltRowBrush", "#182235");
            SetBrush("TextBrush", "#F8FAFC");
            SetBrush("MutedBrush", "#CBD5E1");
            SetBrush("BorderBrush", "#334155");
            SetBrush("AccentBrush", "#38BDF8");
        }
        else
        {
            SetBrush("AppBrush", "#EEF2F7");
            SetBrush("HeaderBrush", "#F8FAFC");
            SetBrush("CardBrush", "#FFFFFF");
            SetBrush("InputBrush", "#F8FAFC");
            SetBrush("ControlBrush", "#F8FAFC");
            SetBrush("ControlTextBrush", "#172033");
            SetBrush("TableHeaderBrush", "#F8FAFC");
            SetBrush("AltRowBrush", "#F1F5F9");
            SetBrush("TextBrush", "#172033");
            SetBrush("MutedBrush", "#64748B");
            SetBrush("BorderBrush", "#D7DEE9");
            SetBrush("AccentBrush", "#2563EB");
        }
    }

    private void SetBrush(string key, string color)
    {
        Resources[key] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
    }
}
