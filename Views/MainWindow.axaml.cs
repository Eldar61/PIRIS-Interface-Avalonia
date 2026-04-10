using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;
using AutoService.Client.ViewModels;

namespace AutoService.Client.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void NavButton_Checked(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is ToggleButton button && DataContext is MainWindowViewModel vm && button.Tag is string sectionName)
        {
            var navTags = new[] { "Клиенты", "Услуги", "Заказы", "Сотрудники" };
            foreach (var other in this.GetVisualDescendants().OfType<ToggleButton>().Where(x => x != button && x.Tag is string tag && navTags.Contains(tag)))
            {
                other.IsChecked = false;
            }

            button.IsChecked = true;
            vm.NavigateTo(sectionName);
        }
    }
}
