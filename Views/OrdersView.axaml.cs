using Avalonia.Controls;
using Avalonia.VisualTree;
using AutoService.Client.Models;
using AutoService.Client.ViewModels;
using AutoService.Client.ViewModels.Editors;
using AutoService.Client.Views.Dialogs;

namespace AutoService.Client.Views;

public partial class OrdersView : UserControl
{
    public OrdersView()
    {
        InitializeComponent();
    }

    private async void AddOrder_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is not OrdersViewModel vm)
            return;

        var editorVm = new OrderEditorViewModel(vm.GetClients(), vm.GetServices(), vm.GenerateNextOrderNumber());
        var dialog = new OrderEditorWindow(editorVm);
        var owner = this.FindAncestorOfType<Window>();

        var result = owner is null ? (bool?)false : await dialog.ShowDialog<bool?>(owner);
        if (result == true && editorVm.ResultOrder is not null)
        {
            vm.SaveOrder(editorVm.ResultOrder);
        }
    }

    private async void ExportOrders_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is not OrdersViewModel vm)
            return;

        var owner = this.FindAncestorOfType<Window>();
        if (owner is not null)
        {
            await vm.ExportOrdersAsync(owner);
        }
    }

    private void DeleteOrder_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is not OrdersViewModel vm || sender is not Control control || control.DataContext is not OrderModel model)
            return;

        vm.DeleteOrder(model);
    }

    private void OrderStatus_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is OrdersViewModel vm)
        {
            vm.ApplyFilter();
        }
    }
}
