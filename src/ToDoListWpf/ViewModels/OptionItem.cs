namespace ToDoListWpf.ViewModels;

public class OptionItem
{
    public OptionItem(string value, string text)
    {
        Value = value;
        Text = text;
    }

    public string Value { get; }

    public string Text { get; }
}
