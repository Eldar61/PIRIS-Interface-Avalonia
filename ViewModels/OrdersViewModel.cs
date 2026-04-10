using AutoService.Client.Models;
using AutoService.Client.Services;
using Avalonia.Controls;
using System.Collections.ObjectModel;

namespace AutoService.Client.ViewModels;

public sealed class OrdersViewModel : ViewModelBase
{
    private readonly IDataStore _dataStore;
    private readonly IExcelExportService _excelExportService;
    private string _searchText = string.Empty;
    private string _selectedStatus = "Все статусы";
    private string _selectedDateSort = "Сначала новые";

    public OrdersViewModel(IDataStore dataStore, IExcelExportService excelExportService)
    {
        _dataStore = dataStore;
        _excelExportService = excelExportService;
        StatusOptions = new[]
        {
            "Новый",
            "В работе",
            "Ожидает запчасти",
            "Готов",
            "Выдан"
        };
        StatusFilterOptions = new[]
        {
            "Все статусы",
            "Новый",
            "В работе",
            "Ожидает запчасти",
            "Готов",
            "Выдан"
        };
        DateSortOptions = new[]
        {
            "Сначала новые",
            "Сначала старые"
        };
        FilteredOrders = new ObservableCollection<OrderModel>();
        ApplyFilter();
    }

    public ObservableCollection<OrderModel> FilteredOrders { get; }
    public IReadOnlyList<string> StatusOptions { get; }
    public IReadOnlyList<string> StatusFilterOptions { get; }
    public IReadOnlyList<string> DateSortOptions { get; }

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

    public string SelectedDateSort
    {
        get => _selectedDateSort;
        set
        {
            if (SetProperty(ref _selectedDateSort, value))
            {
                ApplyFilter();
            }
        }
    }

    public int TotalOrdersCount => _dataStore.Orders.Count;
    public int DisplayedOrdersCount => FilteredOrders.Count;

    public string GenerateNextOrderNumber() => _dataStore.GenerateNextOrderNumber();

    public IReadOnlyList<ClientModel> GetClients() => _dataStore.Clients.ToList();
    public IReadOnlyList<ServiceItemModel> GetServices() => _dataStore.Services.ToList();

    public void SaveOrder(OrderModel model)
    {
        _dataStore.SaveOrder(model);
        ApplyFilter();
    }

    public void DeleteOrder(OrderModel model)
    {
        _dataStore.DeleteOrder(model.Id);
        ApplyFilter();
    }

    public void ApplyFilter()
    {
        var query = SearchText.Trim().ToLowerInvariant();

        IEnumerable<OrderModel> items = _dataStore.Orders.Where(order =>
            (SelectedStatus == "Все статусы" || order.Status == SelectedStatus)
            && (string.IsNullOrWhiteSpace(query)
                || order.ClientName.ToLowerInvariant().Contains(query)
                || order.Number.ToLowerInvariant().Contains(query)
                || order.CarDisplay.ToLowerInvariant().Contains(query)));

        items = SelectedDateSort == "Сначала старые"
            ? items.OrderBy(x => x.CreatedAt)
            : items.OrderByDescending(x => x.CreatedAt);

        FilteredOrders.Clear();
        foreach (var item in items)
        {
            FilteredOrders.Add(item);
        }

        OnPropertyChanged(nameof(TotalOrdersCount));
        OnPropertyChanged(nameof(DisplayedOrdersCount));
    }

    public async Task ExportOrdersAsync(Window owner)
    {
        await _excelExportService.ExportOrdersAsync(owner, FilteredOrders.ToList());
    }
}
