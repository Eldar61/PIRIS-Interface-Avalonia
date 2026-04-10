using AutoService.Client.Models;
using AutoService.Client.Services;
using System.Collections.ObjectModel;

namespace AutoService.Client.ViewModels;

public sealed class ClientsViewModel : ViewModelBase
{
    private readonly IDataStore _dataStore;
    private string _searchText = string.Empty;

    public ClientsViewModel(IDataStore dataStore)
    {
        _dataStore = dataStore;
        FilteredClients = new ObservableCollection<ClientModel>();
        ApplyFilter();
    }

    public ObservableCollection<ClientModel> FilteredClients { get; }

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

    public int TotalClientsCount => _dataStore.Clients.Count;
    public int DisplayedClientsCount => FilteredClients.Count;

    public void SaveClient(ClientModel model)
    {
        _dataStore.SaveClient(model);
        ApplyFilter();
    }

    public void DeleteClient(ClientModel client)
    {
        _dataStore.DeleteClient(client.Id);
        ApplyFilter();
    }

    public void ApplyFilter()
    {
        var query = SearchText.Trim().ToLowerInvariant();

        var items = _dataStore.Clients
            .Where(client =>
                string.IsNullOrWhiteSpace(query)
                || client.FullName.ToLowerInvariant().Contains(query)
                || client.Phone.ToLowerInvariant().Contains(query)
                || client.Email.ToLowerInvariant().Contains(query)
                || client.Cars.Any(car =>
                    car.Brand.ToLowerInvariant().Contains(query)
                    || car.Model.ToLowerInvariant().Contains(query)
                    || car.PlateNumber.ToLowerInvariant().Contains(query)))
            .OrderBy(client => client.FullName)
            .ToList();

        FilteredClients.Clear();
        foreach (var item in items)
        {
            FilteredClients.Add(item);
        }

        OnPropertyChanged(nameof(TotalClientsCount));
        OnPropertyChanged(nameof(DisplayedClientsCount));
    }
}
