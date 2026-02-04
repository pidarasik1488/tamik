using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace tamik.Views;

public partial class LogView : UserControl
{
    public LogView()
    {
        InitializeComponent();
    }

    private void CheckBox_IsCheckedChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }
}