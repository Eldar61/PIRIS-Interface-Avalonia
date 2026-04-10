using Avalonia.Controls;
using AutoService.Client.ViewModels.Editors;

namespace AutoService.Client.Views.Dialogs;

public partial class ClientEditorWindow : Window
{
    public ClientEditorWindow(ClientEditorViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.CloseRequested += (_, result) => Close(result);
    }

    private void RemoveCar_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is ClientEditorViewModel vm && sender is Control control && control.DataContext is CarDraft car)
        {
            vm.RemoveCar(car);
        }
    }
}
