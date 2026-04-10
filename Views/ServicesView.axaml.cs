using Avalonia.Controls;
using Avalonia.VisualTree;
using AutoService.Client.Models;
using AutoService.Client.ViewModels;
using AutoService.Client.ViewModels.Editors;
using AutoService.Client.Views.Dialogs;

namespace AutoService.Client.Views;

public partial class ServicesView : UserControl
{
    public ServicesView()
    {
        InitializeComponent();
    }

    private async void AddService_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is not ServicesViewModel vm)
            return;

        var editorVm = new ServiceEditorViewModel();
        var dialog = new ServiceEditorWindow(editorVm);
        var owner = this.FindAncestorOfType<Window>();

        var result = owner is null ? (bool?)false : await dialog.ShowDialog<bool?>(owner);
        if (result == true && editorVm.ResultService is not null)
        {
            vm.SaveService(editorVm.ResultService);
        }
    }

    private async void EditService_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is not ServicesViewModel vm || sender is not Control control || control.DataContext is not ServiceItemModel model)
            return;

        var editorVm = new ServiceEditorViewModel(model.Clone());
        var dialog = new ServiceEditorWindow(editorVm);
        var owner = this.FindAncestorOfType<Window>();

        var result = owner is null ? (bool?)false : await dialog.ShowDialog<bool?>(owner);
        if (result == true && editorVm.ResultService is not null)
        {
            vm.SaveService(editorVm.ResultService);
        }
    }

    private void DeleteService_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is not ServicesViewModel vm || sender is not Control control || control.DataContext is not ServiceItemModel model)
            return;

        vm.DeleteService(model);
    }
}
