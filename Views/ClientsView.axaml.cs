using Avalonia.Controls;
using Avalonia.VisualTree;
using AutoService.Client.Models;
using AutoService.Client.ViewModels;
using AutoService.Client.ViewModels.Editors;
using AutoService.Client.Views.Dialogs;

namespace AutoService.Client.Views;

public partial class ClientsView : UserControl
{
    public ClientsView()
    {
        InitializeComponent();
    }

    private async void AddClient_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is not ClientsViewModel vm)
            return;

        var editorVm = new ClientEditorViewModel();
        var dialog = new ClientEditorWindow(editorVm);
        var owner = this.FindAncestorOfType<Window>();

        var result = owner is null ? (bool?)false : await dialog.ShowDialog<bool?>(owner);
        if (result == true && editorVm.ResultClient is not null)
        {
            vm.SaveClient(editorVm.ResultClient);
        }
    }

    private async void EditClient_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is not ClientsViewModel vm || sender is not Control control || control.DataContext is not ClientModel client)
            return;

        var editorVm = new ClientEditorViewModel(client.Clone());
        var dialog = new ClientEditorWindow(editorVm);
        var owner = this.FindAncestorOfType<Window>();

        var result = owner is null ? (bool?)false : await dialog.ShowDialog<bool?>(owner);
        if (result == true && editorVm.ResultClient is not null)
        {
            vm.SaveClient(editorVm.ResultClient);
        }
    }

    private void DeleteClient_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is not ClientsViewModel vm || sender is not Control control || control.DataContext is not ClientModel client)
            return;

        vm.DeleteClient(client);
    }
}
