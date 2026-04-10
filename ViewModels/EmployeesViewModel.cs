using AutoService.Client.Models;
using AutoService.Client.Services;
using System.Collections.ObjectModel;

namespace AutoService.Client.ViewModels;

public sealed class EmployeesViewModel : ViewModelBase
{
    private readonly IDataStore _dataStore;
    private string _searchText = string.Empty;
    private string _selectedStatus = "Все статусы";

    public EmployeesViewModel(IDataStore dataStore)
    {
        _dataStore = dataStore;
        StatusOptions = new[] { "Все статусы", "На работе", "Занят ремонтом", "Отпуск" };
        EmployeeStatusOptions = new[] { "На работе", "Занят ремонтом", "Отпуск" };
        FilteredEmployees = new ObservableCollection<EmployeeModel>();
        ScheduleRows = new ObservableCollection<EmployeeScheduleRow>();
        ApplyFilter();
    }

    public ObservableCollection<EmployeeModel> FilteredEmployees { get; }
    public ObservableCollection<EmployeeScheduleRow> ScheduleRows { get; }
    public IReadOnlyList<string> StatusOptions { get; }
    public IReadOnlyList<string> EmployeeStatusOptions { get; }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                ApplyFilter();
            }
        }
    }

    public string SelectedStatus
    {
        get => _selectedStatus;
        set
        {
            if (SetProperty(ref _selectedStatus, value))
            {
                ApplyFilter();
            }
        }
    }

    public void SaveEmployee(EmployeeModel model)
    {
        _dataStore.SaveEmployee(model);
        ApplyFilter();
    }

    public void DeleteEmployee(EmployeeModel model)
    {
        _dataStore.DeleteEmployee(model.Id);
        ApplyFilter();
    }

    public void ApplyFilter()
    {
        var query = SearchText.Trim().ToLowerInvariant();

        var items = _dataStore.Employees
            .Where(employee =>
                (SelectedStatus == "Все статусы" || employee.Status == SelectedStatus)
                && (string.IsNullOrWhiteSpace(query)
                    || employee.FullName.ToLowerInvariant().Contains(query)
                    || employee.Specialization.ToLowerInvariant().Contains(query)
                    || employee.Status.ToLowerInvariant().Contains(query)
                    || employee.Position.ToLowerInvariant().Contains(query)))
            .OrderBy(employee => employee.FullName)
            .ToList();

        FilteredEmployees.Clear();
        foreach (var item in items)
        {
            FilteredEmployees.Add(item);
        }

        ScheduleRows.Clear();
        foreach (var employee in items)
        {
            foreach (var entry in employee.Schedule)
            {
                ScheduleRows.Add(new EmployeeScheduleRow
                {
                    EmployeeName = employee.FullName,
                    Position = employee.Position,
                    DayName = entry.DayName,
                    TimeRange = entry.TimeRange,
                    Status = employee.Status
                });
            }
        }
    }
}

public sealed class EmployeeScheduleRow
{
    public string EmployeeName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string DayName { get; set; } = string.Empty;
    public string TimeRange { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
