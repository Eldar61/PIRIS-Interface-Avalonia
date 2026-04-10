using Avalonia.Controls;
using Avalonia.VisualTree;
using AutoService.Client.Models;
using AutoService.Client.ViewModels;
using AutoService.Client.ViewModels.Editors;
using AutoService.Client.Views.Dialogs;

namespace AutoService.Client.Views;

public partial class EmployeesView : UserControl
{
    public EmployeesView()
    {
        InitializeComponent();
    }

    private async void AddEmployee_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is not EmployeesViewModel vm)
            return;

        var editorVm = new EmployeeEditorViewModel();
        var dialog = new EmployeeEditorWindow(editorVm);
        var owner = this.FindAncestorOfType<Window>();

        var result = owner is null ? (bool?)false : await dialog.ShowDialog<bool?>(owner);
        if (result == true && editorVm.ResultEmployee is not null)
        {
            vm.SaveEmployee(editorVm.ResultEmployee);
        }
    }

    private async void EditEmployee_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is not EmployeesViewModel vm || sender is not Control control || control.DataContext is not EmployeeModel model)
            return;

        var editorVm = new EmployeeEditorViewModel(model.Clone());
        var dialog = new EmployeeEditorWindow(editorVm);
        var owner = this.FindAncestorOfType<Window>();

        var result = owner is null ? (bool?)false : await dialog.ShowDialog<bool?>(owner);
        if (result == true && editorVm.ResultEmployee is not null)
        {
            vm.SaveEmployee(editorVm.ResultEmployee);
        }
    }

    private void DeleteEmployee_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is not EmployeesViewModel vm || sender is not Control control || control.DataContext is not EmployeeModel model)
            return;

        vm.DeleteEmployee(model);
    }

    private void EmployeeStatus_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is EmployeesViewModel vm)
        {
            vm.ApplyFilter();
        }
    }
}
