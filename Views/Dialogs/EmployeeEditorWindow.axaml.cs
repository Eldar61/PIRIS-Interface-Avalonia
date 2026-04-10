using Avalonia.Controls;
using AutoService.Client.ViewModels.Editors;

namespace AutoService.Client.Views.Dialogs;

public partial class EmployeeEditorWindow : Window
{
    public EmployeeEditorWindow(EmployeeEditorViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.CloseRequested += (_, result) => Close(result);
    }
}
