using AutoService.Client.Models;
using AutoService.Client.Services;
using System.Collections.ObjectModel;

namespace AutoService.Client.ViewModels;

public sealed class ServicesViewModel : ViewModelBase
{
    private readonly IDataStore _dataStore;
    private string _searchText = string.Empty;
    private string _selectedCategory = "Все категории";

    public ServicesViewModel(IDataStore dataStore)
    {
        _dataStore = dataStore;
        Categories = new[]
        {
            "Все категории",
            "Ремонт",
            "Диагностика",
            "ТО",
            "Электрика",
            "Шиномонтаж",
            "Кузовной ремонт"
        };

        FilteredServices = new ObservableCollection<ServiceItemModel>();
        ApplyFilter();
    }

    public ObservableCollection<ServiceItemModel> FilteredServices { get; }
    public IReadOnlyList<string> Categories { get; }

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

    public string SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (SetProperty(ref _selectedCategory, value))
            {
                ApplyFilter();
            }
        }
    }

    public int TotalServicesCount => _dataStore.Services.Count;
    public int DisplayedServicesCount => FilteredServices.Count;

    public void SaveService(ServiceItemModel model)
    {
        _dataStore.SaveService(model);
        ApplyFilter();
    }

    public void DeleteService(ServiceItemModel model)
    {
        _dataStore.DeleteService(model.Id);
        ApplyFilter();
    }

    public void ApplyFilter()
    {
        var query = SearchText.Trim().ToLowerInvariant();

        var items = _dataStore.Services
            .Where(service =>
                (SelectedCategory == "Все категории" || service.Category == SelectedCategory)
                && (string.IsNullOrWhiteSpace(query)
                    || service.Name.ToLowerInvariant().Contains(query)
                    || service.Description.ToLowerInvariant().Contains(query)
                    || service.Category.ToLowerInvariant().Contains(query)))
            .OrderBy(service => service.Category)
            .ThenBy(service => service.Name)
            .ToList();

        FilteredServices.Clear();
        foreach (var item in items)
        {
            FilteredServices.Add(item);
        }

        OnPropertyChanged(nameof(TotalServicesCount));
        OnPropertyChanged(nameof(DisplayedServicesCount));
    }
}
