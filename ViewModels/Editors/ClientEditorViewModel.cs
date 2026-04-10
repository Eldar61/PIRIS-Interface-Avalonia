using AutoService.Client.Models;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AutoService.Client.ViewModels.Editors;

public sealed class ClientEditorViewModel : ViewModelBase
{
    private readonly Guid _clientId;
    private string _fullName = string.Empty;
    private string _phone = string.Empty;
    private string _email = string.Empty;
    private string _validationMessage = string.Empty;

    public ClientEditorViewModel(ClientModel? source = null)
    {
        _clientId = source?.Id ?? Guid.NewGuid();
        _fullName = source?.FullName ?? string.Empty;
        _phone = source?.Phone ?? string.Empty;
        _email = source?.Email ?? string.Empty;

        Cars = new ObservableCollection<CarDraft>(
            source?.Cars.Select(car => new CarDraft
            {
                Id = car.Id,
                Brand = car.Brand,
                Model = car.Model,
                PlateNumber = car.PlateNumber,
                YearText = car.Year.ToString()
            }) ?? Enumerable.Empty<CarDraft>());

        AddCarCommand = new RelayCommand(AddCar);
        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(() => CloseRequested?.Invoke(this, false));

        if (Cars.Count == 0)
        {
            AddCar();
        }
    }

    public event EventHandler<bool>? CloseRequested;

    public ObservableCollection<CarDraft> Cars { get; }
    public IRelayCommand AddCarCommand { get; }
    public IRelayCommand SaveCommand { get; }
    public IRelayCommand CancelCommand { get; }

    public ClientModel? ResultClient { get; private set; }

    public string Title => string.IsNullOrWhiteSpace(FullName) ? "Новый клиент" : "Карточка клиента";

    public string FullName
    {
        get => _fullName;
        set => SetProperty(ref _fullName, value);
    }

    public string Phone
    {
        get => _phone;
        set => SetProperty(ref _phone, value);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string ValidationMessage
    {
        get => _validationMessage;
        set => SetProperty(ref _validationMessage, value);
    }

    public void RemoveCar(CarDraft car)
    {
        Cars.Remove(car);
        if (Cars.Count == 0)
        {
            AddCar();
        }
    }

    private void AddCar()
    {
        Cars.Add(new CarDraft { YearText = DateTime.Now.Year.ToString() });
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(FullName))
        {
            ValidationMessage = "Укажите ФИО клиента.";
            return;
        }

        var cars = new ObservableCollection<CarModel>();
        foreach (var car in Cars)
        {
            if (string.IsNullOrWhiteSpace(car.Brand) || string.IsNullOrWhiteSpace(car.Model) || string.IsNullOrWhiteSpace(car.PlateNumber))
            {
                ValidationMessage = "Для каждого автомобиля заполните марку, модель и гос. номер.";
                return;
            }

            if (!int.TryParse(car.YearText, out var year))
            {
                ValidationMessage = "Год автомобиля должен быть числом.";
                return;
            }

            cars.Add(new CarModel
            {
                Id = car.Id,
                Brand = car.Brand.Trim(),
                Model = car.Model.Trim(),
                PlateNumber = car.PlateNumber.Trim().ToUpperInvariant(),
                Year = year
            });
        }

        ResultClient = new ClientModel
        {
            Id = _clientId,
            FullName = FullName.Trim(),
            Phone = Phone.Trim(),
            Email = Email.Trim(),
            Cars = cars
        };

        ValidationMessage = string.Empty;
        CloseRequested?.Invoke(this, true);
    }
}

public sealed class CarDraft : ViewModelBase
{
    private string _brand = string.Empty;
    private string _model = string.Empty;
    private string _plateNumber = string.Empty;
    private string _yearText = string.Empty;

    public Guid Id { get; set; } = Guid.NewGuid();

    public string Brand
    {
        get => _brand;
        set => SetProperty(ref _brand, value);
    }

    public string Model
    {
        get => _model;
        set => SetProperty(ref _model, value);
    }

    public string PlateNumber
    {
        get => _plateNumber;
        set => SetProperty(ref _plateNumber, value);
    }

    public string YearText
    {
        get => _yearText;
        set => SetProperty(ref _yearText, value);
    }
}
