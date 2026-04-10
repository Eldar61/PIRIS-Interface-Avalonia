using AutoService.Client.Models;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace AutoService.Client.ViewModels.Editors;

public sealed class OrderEditorViewModel : ViewModelBase
{
    private readonly string _orderNumber;
    private ClientModel? _selectedClient;
    private CarModel? _selectedCar;
    private ServiceItemModel? _selectedService;
    private int _selectedQuantity = 1;
    private DateTimeOffset? _scheduledDate = DateTimeOffset.Now;
    private string _validationMessage = string.Empty;

    public OrderEditorViewModel(IEnumerable<ClientModel> clients, IEnumerable<ServiceItemModel> services, string orderNumber)
    {
        _orderNumber = orderNumber;
        Clients = new ObservableCollection<ClientModel>(clients.OrderBy(x => x.FullName));
        AvailableServices = new ObservableCollection<ServiceItemModel>(services.OrderBy(x => x.Category).ThenBy(x => x.Name));
        AvailableCars = new ObservableCollection<CarModel>();
        SelectedLines = new ObservableCollection<EditableOrderLine>();

        AddServiceCommand = new RelayCommand(AddService);
        CreateOrderCommand = new RelayCommand(CreateOrder);
        CancelCommand = new RelayCommand(() => CloseRequested?.Invoke(this, false));

        if (Clients.Count > 0)
        {
            SelectedClient = Clients[0];
        }

        if (AvailableServices.Count > 0)
        {
            SelectedService = AvailableServices[0];
        }
    }

    public event EventHandler<bool>? CloseRequested;

    public ObservableCollection<ClientModel> Clients { get; }
    public ObservableCollection<CarModel> AvailableCars { get; }
    public ObservableCollection<ServiceItemModel> AvailableServices { get; }
    public ObservableCollection<EditableOrderLine> SelectedLines { get; }

    public IRelayCommand AddServiceCommand { get; }
    public IRelayCommand CreateOrderCommand { get; }
    public IRelayCommand CancelCommand { get; }

    public OrderModel? ResultOrder { get; private set; }

    public IReadOnlyList<int> QuantityOptions { get; } = Enumerable.Range(1, 10).ToList();

    public string Title => $"Создание заказа {_orderNumber}";
    public string TotalLabel => $"{SelectedLines.Sum(x => x.LineTotal):N0} ₽";

    public ClientModel? SelectedClient
    {
        get => _selectedClient;
        set
        {
            if (SetProperty(ref _selectedClient, value))
            {
                ReloadCars();
            }
        }
    }

    public CarModel? SelectedCar
    {
        get => _selectedCar;
        set => SetProperty(ref _selectedCar, value);
    }

    public ServiceItemModel? SelectedService
    {
        get => _selectedService;
        set => SetProperty(ref _selectedService, value);
    }

    public int SelectedQuantity
    {
        get => _selectedQuantity;
        set => SetProperty(ref _selectedQuantity, value);
    }

    public DateTimeOffset? ScheduledDate
    {
        get => _scheduledDate;
        set => SetProperty(ref _scheduledDate, value);
    }

    public string ValidationMessage
    {
        get => _validationMessage;
        set => SetProperty(ref _validationMessage, value);
    }

    public void RemoveLine(EditableOrderLine line)
    {
        line.PropertyChanged -= LineOnPropertyChanged;
        SelectedLines.Remove(line);
        RefreshTotals();
    }

    public void RefreshTotals()
    {
        OnPropertyChanged(nameof(TotalLabel));
    }

    private void ReloadCars()
    {
        AvailableCars.Clear();
        foreach (var car in SelectedClient?.Cars ?? Enumerable.Empty<CarModel>())
        {
            AvailableCars.Add(car);
        }

        SelectedCar = AvailableCars.FirstOrDefault();
    }

    private void AddService()
    {
        if (SelectedService is null)
        {
            return;
        }

        var existing = SelectedLines.FirstOrDefault(x => x.ServiceId == SelectedService.Id);
        if (existing is not null)
        {
            existing.Quantity += SelectedQuantity;
        }
        else
        {
            var line = new EditableOrderLine
            {
                ServiceId = SelectedService.Id,
                ServiceName = SelectedService.Name,
                Quantity = SelectedQuantity,
                UnitPrice = SelectedService.Price
            };

            line.PropertyChanged += LineOnPropertyChanged;
            SelectedLines.Add(line);
        }

        RefreshTotals();
    }

    private void LineOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EditableOrderLine.Quantity))
        {
            RefreshTotals();
        }
    }

    private void CreateOrder()
    {
        if (SelectedClient is null)
        {
            ValidationMessage = "Выберите клиента.";
            return;
        }

        if (SelectedCar is null)
        {
            ValidationMessage = "Выберите автомобиль клиента.";
            return;
        }

        if (SelectedLines.Count == 0)
        {
            ValidationMessage = "Добавьте хотя бы одну услугу.";
            return;
        }

        ResultOrder = new OrderModel
        {
            Number = _orderNumber,
            ClientId = SelectedClient.Id,
            ClientName = SelectedClient.FullName,
            CarId = SelectedCar.Id,
            CarDisplay = SelectedCar.DisplayName,
            CreatedAt = DateTime.Now,
            ScheduledFor = (ScheduledDate ?? DateTimeOffset.Now).DateTime,
            Status = "Новый",
            Items = new ObservableCollection<OrderLineModel>(SelectedLines.Select(line => new OrderLineModel
            {
                ServiceId = line.ServiceId,
                ServiceName = line.ServiceName,
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice
            }))
        };

        ValidationMessage = string.Empty;
        CloseRequested?.Invoke(this, true);
    }
}

public sealed class EditableOrderLine : ViewModelBase
{
    private int _quantity = 1;

    public Guid ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }

    public IReadOnlyList<int> QuantityOptions { get; } = Enumerable.Range(1, 10).ToList();

    public int Quantity
    {
        get => _quantity;
        set
        {
            var normalized = value <= 0 ? 1 : value;
            if (SetProperty(ref _quantity, normalized))
            {
                OnPropertyChanged(nameof(LineTotal));
                OnPropertyChanged(nameof(LineTotalLabel));
            }
        }
    }

    public decimal LineTotal => Quantity * UnitPrice;
    public string UnitPriceLabel => $"{UnitPrice:N0} ₽";
    public string LineTotalLabel => $"{LineTotal:N0} ₽";
}
