using Avalonia.Controls;
using AutoService.Client.ViewModels.Editors;

namespace AutoService.Client.Views.Dialogs;

public partial class OrderEditorWindow : Window
{
    public OrderEditorWindow(OrderEditorViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.CloseRequested += (_, result) => Close(result);
    }

    private void RemoveLine_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is OrderEditorViewModel vm && sender is Control control && control.DataContext is EditableOrderLine line)
        {
            vm.RemoveLine(line);
        }
    }

    private void LineQuantity_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is OrderEditorViewModel vm)
        {
            vm.RefreshTotals();
        }
    }
}
