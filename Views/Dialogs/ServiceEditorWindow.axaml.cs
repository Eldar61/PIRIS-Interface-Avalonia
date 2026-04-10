using Avalonia.Controls;
using AutoService.Client.ViewModels.Editors;

namespace AutoService.Client.Views.Dialogs;

public partial class ServiceEditorWindow : Window
{
    public ServiceEditorWindow(ServiceEditorViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.CloseRequested += (_, result) => Close(result);
    }
}
